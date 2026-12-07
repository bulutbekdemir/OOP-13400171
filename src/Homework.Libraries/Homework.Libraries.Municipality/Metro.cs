using Homework.Libraries.Core;

namespace Homework.Libraries.Municipality;

public class Metro : Entity, ITasimaAraci
{
    public int Capacity { get; }
    public string RouteNumber { get; }

    public Metro(int capacity, string routeNumber)
    {
        this.Capacity = capacity;
        this.RouteNumber = routeNumber;
    }

    public string YolcuAl()
    {
        return $"Metro {this.RouteNumber}: passenger boarded from the platform.";
    }

    public string UcretTahsilEt()
    {
        return $"Metro {this.Id}{this.RouteNumber}: fare collected at the turnstile.";
    }
}