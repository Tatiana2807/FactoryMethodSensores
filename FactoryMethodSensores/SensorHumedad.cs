using System;

public class SensorHumedad : ISensor
{
    public void Medir()
    {
        Console.WriteLine("Midiendo humedad: 60%");
    }
}