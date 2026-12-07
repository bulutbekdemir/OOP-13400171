namespace Homework.Libraries.Municipality;

public interface ITasimaAraci
{
    int Capacity { get; }
    string RouteNumber { get; }

    string YolcuAl();
    string UcretTahsilEt();
}
