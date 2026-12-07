namespace Homework.Runtime.Animal;

/// <summary>
/// RPC request comes from Tauri
/// </summary>
public record RpcRequest(
    string Id,
    string Action,
    string? Type = null,
    string? Name = null,
    string? Sound = null,
    Guid? TargetId = null,
    bool? IsGonna = null,
    bool RabiesVaccinated = false
);

public record AnimalObjModel(
    Guid Id,
    string Type,
    string Name,
    string SoundResult,
    string VaccinationStatus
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