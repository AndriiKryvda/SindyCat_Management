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
public class CommitmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CommitmentsController(AppDbContext db) => _db = db;

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role)!;

    // ── Create commitment on an order ───────────────
    [HttpPost("order/{orderId:int}")]
    public async Task<IActionResult> Create(int orderId, [FromBody] CreateCommitmentRequest req)
    {
        var order = await _db.Orders
            .Include(o => o.Commitments)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.IsActive);

        if (order is null) return NotFound(new { message = "Order not found or inactive." });

        var alreadyCommitted = order.Commitments.Any(c => c.UserId == CurrentUserId && !c.IsArchived);
        if (alreadyCommitted)
            return BadRequest(new { message = "You already have a commitment on this order." });

        var commitment = new Commitment
        {
            OrderId = orderId,
            UserId = CurrentUserId,
            ItemsCommitted = req.ItemsCommitted
        };
        _db.Commitments.Add(commitment);
        await _db.SaveChangesAsync();

        await _db.Entry(commitment).Reference(c => c.User).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = commitment.Id }, ToDto(commitment));
    }

    // ── Get commitment by id ────────────────────────
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Commitments.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
        if (c is null) return NotFound();

        // Users can only see their own commitments in detail; admins can see all
        if (CurrentRole != "Admin" && c.UserId != CurrentUserId)
            return Forbid();

        return Ok(ToDto(c));
    }

    // ── Update commitment (owner or admin) ──────────
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCommitmentRequest req)
    {
        var c = await _db.Commitments.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
        if (c is null) return NotFound();

        if (CurrentRole != "Admin" && c.UserId != CurrentUserId)
            return Forbid();

        if (req.ItemsCommitted.HasValue) c.ItemsCommitted = req.ItemsCommitted.Value;
        if (req.ItemsPrinted.HasValue) c.ItemsPrinted = Math.Min(req.ItemsPrinted.Value, c.ItemsCommitted);
        if (req.ItemsSent.HasValue) c.ItemsSent = Math.Min(req.ItemsSent.Value, c.ItemsPrinted);
        if (req.TrackingIds is not null) c.TrackingIds = req.TrackingIds;

        c.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToDto(c));
    }

    // ── My commitments (across all orders) ──────────
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine([FromQuery] bool? archived)
    {
        var query = _db.Commitments
            .Include(c => c.User)
            .Include(c => c.Order)
            .Where(c => c.UserId == CurrentUserId);

        if (archived.HasValue)
            query = query.Where(c => c.IsArchived == archived.Value);

        var list = await query
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync();

        return Ok(list.Select(ToDto));
    }

    // ── Archive / unarchive commitment (owner or admin) ─
    [HttpPatch("{id:int}/archive")]
    public async Task<IActionResult> ToggleArchive(int id, [FromBody] ArchiveCommitmentRequest req)
    {
        var c = await _db.Commitments.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
        if (c is null) return NotFound();

        if (CurrentRole != "Admin" && c.UserId != CurrentUserId)
            return Forbid();

        c.IsArchived = req.IsArchived;
        c.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToDto(c));
    }

    private static CommitmentDto ToDto(Commitment c) =>
        new(c.Id, c.OrderId, c.UserId, c.User.Nickname, c.User.Email,
            c.ItemsCommitted, c.ItemsPrinted, c.ItemsSent,
            c.TrackingIds, c.CreatedAt, c.UpdatedAt, c.IsArchived);
}
