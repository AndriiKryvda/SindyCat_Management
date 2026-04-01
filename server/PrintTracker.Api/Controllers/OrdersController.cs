using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrintTracker.Api.Data;
using PrintTracker.Api.DTOs;
using PrintTracker.Api.Models;

namespace PrintTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role)!;

    // ── List active orders (all users) ──────────────
    [HttpGet]
    public async Task<IActionResult> GetActive()
    {
        var orders = await _db.Orders
            .Include(o => o.Commitments)
            .Where(o => o.IsActive)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders.Select(ToListDto));
    }

    // ── List inactive orders (admin only) ───────────
    [HttpGet("inactive")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetInactive()
    {
        var orders = await _db.Orders
            .Include(o => o.Commitments)
            .Where(o => !o.IsActive)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders.Select(ToListDto));
    }

    // ── Single order detail ─────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Commitments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();

        return Ok(ToDetailDto(order));
    }

    // ── Create order (admin only) ───────────────────
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
    {
        var order = new Order
        {
            Name = req.Name,
            ModelFileLink = req.ModelFileLink,
            Description = req.Description,
            TotalItems = req.TotalItems,
            EtaDate = req.EtaDate.HasValue ? DateTime.SpecifyKind(req.EtaDate.Value, DateTimeKind.Utc) : null
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, ToListDto(order));
    }

    // ── Upload screenshot (admin only) ──────────────
    [HttpPost("{id:int}/screenshot")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UploadScreenshot(int id, IFormFile file)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        if (file.Length == 0 || file.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "File must be between 1 byte and 10 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png"))
            return BadRequest(new { message = "Only JPEG/PNG allowed." });

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        order.ScreenshotData = ms.ToArray();
        order.ScreenshotContentType = file.ContentType;

        await _db.SaveChangesAsync();
        return Ok(new { hasScreenshot = true });
    }

    // ── Serve screenshot from DB ────────────────────
    [HttpGet("{id:int}/screenshot")]
    public async Task<IActionResult> GetScreenshot(int id)
    {
        var order = await _db.Orders
            .Where(o => o.Id == id)
            .Select(o => new { o.ScreenshotData, o.ScreenshotContentType })
            .FirstOrDefaultAsync();

        if (order?.ScreenshotData is null)
            return NotFound();

        return File(order.ScreenshotData, order.ScreenshotContentType ?? "image/jpeg");
    }

    // ── Update order (admin only) ───────────────────
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderRequest req)
    {
        var order = await _db.Orders.Include(o => o.Commitments).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        if (req.Name is not null) order.Name = req.Name;
        if (req.ModelFileLink is not null) order.ModelFileLink = req.ModelFileLink;
        if (req.Description is not null) order.Description = req.Description;
        if (req.TotalItems.HasValue) order.TotalItems = req.TotalItems.Value;
        if (req.EtaDate.HasValue) order.EtaDate = DateTime.SpecifyKind(req.EtaDate.Value, DateTimeKind.Utc);

        await _db.SaveChangesAsync();
        return Ok(ToListDto(order));
    }

    // ── Hide order (admin only) ─────────────────────
    [HttpPut("{id:int}/hide")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Hide(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return NotFound();
        order.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ── Restore order (admin only) ──────────────────
    [HttpPut("{id:int}/restore")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Restore(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return NotFound();
        order.IsActive = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ── Mapping helpers ─────────────────────────────
    private static OrderListDto ToListDto(Order o) =>
        new(o.Id, o.Name, o.ScreenshotData != null, o.ModelFileLink,
            o.TotalItems, o.ItemsTaken, o.ItemsSent,
            o.CreatedAt, o.EtaDate, o.IsActive);

    private static OrderDetailDto ToDetailDto(Order o) =>
        new(o.Id, o.Name, o.ScreenshotData != null, o.ModelFileLink,
            o.Description, o.TotalItems, o.ItemsTaken, o.ItemsSent,
            o.CreatedAt, o.EtaDate, o.IsActive,
            o.Commitments.Select(c => new CommitmentDto(
                c.Id, c.OrderId, c.UserId, c.User.Nickname, c.User.Email,
                c.ItemsCommitted, c.ItemsPrinted, c.ItemsSent,
                c.TrackingIds, c.CreatedAt, c.UpdatedAt, c.IsArchived)).ToList());
}
