using System.ComponentModel.DataAnnotations;

namespace PrintTracker.Api.DTOs;

// ── Auth ────────────────────────────────────────────
public record LoginRequest(
    [Required] string Email,
    [Required] string Password);

public record AuthResponse(string Token, UserDto User);

public record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, MinLength(8)] string NewPassword);

// ── User ────────────────────────────────────────────
public record UserDto(int Id, string Email, string Nickname, string Role, bool IsActive, DateTime CreatedAt);

public record CreateUserRequest(
    [Required, EmailAddress] string Email,
    [Required, MaxLength(100)] string Nickname,
    [Required, MinLength(8)] string Password,
    [Required] string Role);

public record UpdateUserRequest(
    [MaxLength(100)] string? Nickname,
    string? Role,
    string? Password,
    bool? IsActive);

public record UpdateProfileRequest([Required, MaxLength(100)] string Nickname);

// ── Order ───────────────────────────────────────────
public record OrderListDto(
    int Id, string Name, bool HasScreenshot, string? ModelFileLink,
    int TotalItems, int ItemsTaken, int ItemsSent,
    DateTime CreatedAt, DateTime? EtaDate, bool IsActive);

public record OrderDetailDto(
    int Id, string Name, bool HasScreenshot, string? ModelFileLink,
    string? Description, int TotalItems, int ItemsTaken, int ItemsSent,
    DateTime CreatedAt, DateTime? EtaDate, bool IsActive,
    List<CommitmentDto> Commitments);

public record CreateOrderRequest(
    [Required, MaxLength(300)] string Name,
    [MaxLength(1000)] string? ModelFileLink,
    string? Description,
    [Range(1, int.MaxValue)] int TotalItems,
    DateTime? EtaDate);

public record UpdateOrderRequest(
    [MaxLength(300)] string? Name,
    [MaxLength(1000)] string? ModelFileLink,
    string? Description,
    [Range(1, int.MaxValue)] int? TotalItems,
    DateTime? EtaDate);

// ── Commitment ──────────────────────────────────────
public record CommitmentDto(
    int Id, int OrderId, int UserId, string UserNickname, string UserEmail,
    int ItemsCommitted, int ItemsPrinted, int ItemsSent,
    string? TrackingIds, DateTime CreatedAt, DateTime UpdatedAt,
    bool IsArchived);

public record CreateCommitmentRequest(
    [Range(1, int.MaxValue)] int ItemsCommitted);

public record UpdateCommitmentRequest(
    [Range(1, int.MaxValue)] int? ItemsCommitted,
    [Range(0, int.MaxValue)] int? ItemsPrinted,
    [Range(0, int.MaxValue)] int? ItemsSent,
    string? TrackingIds);

public record ArchiveCommitmentRequest(bool IsArchived);
