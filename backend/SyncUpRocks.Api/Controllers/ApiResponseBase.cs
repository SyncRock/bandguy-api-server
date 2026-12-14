namespace SyncUpRocks.Api.Controllers;

public record ApiResponseBase<T>(
    bool Success,
    T? Data,
    string? ErrorMessage = null,
    string? ErrorCode = null);

public record ApiResponseDefault(bool Success = true, string? ErrorMessage = null, string? ErrorCode = null);