using Homework.Libraries.Core;

namespace Homework.Libraries.Municipality;

public class Bus : Entity, ITasimaAraci
{
    public int Capacity { get; }
    public string RouteNumber { get; }

    public Bus(int capacity, string routeNumber)
    {
        this.Capacity = capacity;
        this.RouteNumber = routeNumber;
    }

    public string YolcuAl()
    {
        return $"Bus {this.RouteNumber}: passenger boarded through the front door.";
    }

    public string UcretTahsilEt()
    {
        return $"Bus {this.Id}{this.RouteNumber}: fare collected by the card reader.";
    }
}