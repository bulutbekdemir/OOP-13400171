namespace Homework.Runtime.Municipality;

/// <summary>
/// RPC request comes from Tauri
/// </summary>
public record RpcRequest(
    string Id,
    string Action,
    string? Type = null,
    string? RouteNumber = null,
    int Capacity = 0,
    Guid? TargetId = null
);

/// <summary>
/// RPC response sent out from .NET
/// </summary>
public record RpcResponse(
    string Id,
    bool Ok,
    object? Data = null,
    string? Error = null
);