using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Seleccione un sensor:");
        Console.WriteLine("1. Temperatura");
        Console.WriteLine("2. Humedad");
        Console.WriteLine("3. Presión");

        string opcion = Console.ReadLine();
        string tipo = "";

        switch (opcion)
        {
            case "1":
                tipo = "temperatura";
                break;
            case "2":
                tipo = "humedad";
                break;
            case "3":
                tipo = "presion";
                break;
            default:
                Console.WriteLine("Opción inválida");
                return;
        }

        ISensor sensor = SensorFactory.CrearSensor(tipo);
        sensor.Medir();
    }
}
