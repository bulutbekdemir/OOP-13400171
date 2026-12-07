using System.Text.Json;
using Homework.Libraries.Animal;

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
    bool? IsGonna = null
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


var animals = new Dictionary<Guid, Animal>();
var jsonOptions = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

while (true)
{
    string? line = Console.ReadLine();

    if (line == null)
        break;

    if (string.IsNullOrWhiteSpace(line))
        continue;

    RpcResponse response;

    try
    {
        var request = JsonSerializer.Deserialize<RpcRequest>(line, jsonOptions);

        if (request == null)
            response = new RpcResponse("unknown", false, Error: "Empty request.");
        else
            response = HandleRequest(request);
    }
    catch (Exception ex)
    {
        response = new RpcResponse("unknown", false, Error: ex.Message);
    }

    Console.WriteLine(JsonSerializer.Serialize(response, jsonOptions));
    Console.Out.Flush();
}

RpcResponse HandleRequest(RpcRequest request)
{
    if (request.Action == "create")
    {
        string name = "Unnamed"; 
        if(request.Name != null)
            name = request.Name;
        string sound = "IDK WHAT TO SAY"; 
        if(request.Sound != null)
            sound = request.Sound;
        string? type = request.Type?.ToLowerInvariant();
        Animal animal;

        if (type == "dog")
            animal = new Dog(name, sound);
        else if (type == "duck")
            animal = new Duck(name, sound);
        else
            return new RpcResponse(request.Id, false, Error: "Choose dog or duck.");

        animals[animal.Id] = animal;
        return new RpcResponse(request.Id, true, ToDto(animal));
    }

    if (request.Action == "list")
    {
        var result = new List<AnimalObjModel>();

        // Able to reach all on IIterable Dictionary Obj
        foreach (Animal animal in animals.Values)
        {
            result.Add(ToDto(animal));
        }

        return new RpcResponse(request.Id, true, result);
    }

    if (request.Action != "speak" && request.Action != "check_rabies")
        return new RpcResponse(request.Id, false, Error: "Unknown action.");

    if (request.TargetId == null ||
        !animals.TryGetValue(request.TargetId.Value, out var selectedAnimal))
    {
        return new RpcResponse(request.Id, false, Error: "Animal not found.");
    }

    if (request.Action == "speak")
    {
        string message = GetSound(selectedAnimal);
        return new RpcResponse(request.Id, true, new { message });
    }

    string status;

    if (selectedAnimal is Dog dog && request.IsGonna.HasValue)
        status = dog.IsVaccinatedAgainstRabies(request.IsGonna.Value);
    else
        status = selectedAnimal.IsVaccinatedAgainstRabies();

    return new RpcResponse(request.Id, true, new { status });
}

static string GetSound(Animal animal)
{
    if (animal is ICanSpeak speaker)
        return speaker.SesCikar();

    return "";
}

static AnimalObjModel ToDto(Animal animal)
{
    return new AnimalObjModel(
        animal.Id,
        animal.GetType().Name,
        animal.Name,
        GetSound(animal),
        animal.IsVaccinatedAgainstRabies()
    );
}