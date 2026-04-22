using System;

public class SensorTemperatura : ISensor
{
    public void Medir()
    {
        Console.WriteLine("Midiendo temperatura: 25°C");
    }
}