using System;

public class SensorFactory
{
    public static ISensor CrearSensor(string tipo)
    {
        switch (tipo.ToLower())
        {
            case "temperatura":
                return new SensorTemperatura();

            case "humedad":
                return new SensorHumedad();

            case "presion":
                return new SensorPresion();

            default:
                throw new ArgumentException("Tipo de sensor no válido");
        }
    }
}