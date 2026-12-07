using System.Text.Json;
using Homework.Runtime.Municipality;
using Homework.Libraries.Municipality;
using Homework.Libraries.Core;

var vehicles = new Dictionary<Guid, ITasimaAraci>();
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
        if (request.Capacity <= 0)
            return new RpcResponse(request.Id, false, Error: "Enter a positive capacity.");

        if (string.IsNullOrWhiteSpace(request.RouteNumber))
            return new RpcResponse(request.Id, false, Error: "Enter a route number.");

        Entity vehicle;

        if (request.Type == "bus")
            vehicle = new Bus(request.Capacity, request.RouteNumber);
        else if (request.Type == "metro")
            vehicle = new Metro(request.Capacity, request.RouteNumber);
        else
            return new RpcResponse(request.Id, false, Error: "Choose bus or metro.");

        ITasimaAraci transport = (ITasimaAraci)vehicle;
        vehicles.Add(vehicle.Id, transport);
        return new RpcResponse(request.Id, true, ToDto(vehicle.Id, transport));
    }

    if (request.Action == "list")
    {
        var result = new List<object>();

        foreach (var entry in vehicles)
        {
            result.Add(ToDto(entry.Key, entry.Value));
        }

        return new RpcResponse(request.Id, true, result);
    }

    if (request.Action != "board" && request.Action != "charge")
        return new RpcResponse(request.Id, false, Error: "Unknown action.");

    if (request.TargetId == null ||
        !vehicles.TryGetValue(request.TargetId.Value, out var selectedVehicle))
    {
        return new RpcResponse(request.Id, false, Error: "Vehicle not found.");
    }

    if (request.Action == "board")
    {
        string message = selectedVehicle.YolcuAl();
        return new RpcResponse(request.Id, true, new { message });
    }

    string fareMessage = selectedVehicle.UcretTahsilEt();
    return new RpcResponse(request.Id, true, new { message = fareMessage });
}

static object ToDto(Guid id, ITasimaAraci vehicle)
{
    return new
    {
        id,
        type = vehicle is Bus ? "bus" : "metro",
        routeNumber = vehicle.RouteNumber,
        capacity = vehicle.Capacity
    };
}
