using System;
using System.Collections.Generic;

public interface ITransport
{
    string Model { get; set; }
    int Speed { get; set; }

    void Move();
    void FuelUp();
}

public class Car : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }

    public void Move()
    {
        Console.WriteLine($"Автомобиль {Model} движется со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Автомобиль {Model} заправлен бензином.");
    }
}

public class Motorcycle : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }

    public void Move()
    {
        Console.WriteLine($"Мотоцикл {Model} едет со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Мотоцикл {Model} заправлен бензином.");
    }
}

public class Plane : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }

    public void Move()
    {
        Console.WriteLine($"Самолёт {Model} летит со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Самолёт {Model} заправлен авиационным топливом.");
    }
}

public class Bicycle : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }

    public void Move()
    {
        Console.WriteLine($"Велосипед {Model} едет со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Велосипед {Model} не требует топлива – достаточно педалей!");
    }
}

public abstract class TransportFactory
{
    public abstract ITransport CreateTransport(string model, int speed);
}

public class CarFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed)
    {
        return new Car { Model = model, Speed = speed };
    }
}

public class MotorcycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed)
    {
        return new Motorcycle { Model = model, Speed = speed };
    }
}

public class PlaneFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed)
    {
        return new Plane { Model = model, Speed = speed };
    }
}

public class BicycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed)
    {
        return new Bicycle { Model = model, Speed = speed };
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var factories = new Dictionary<string, TransportFactory>
        {
            { "car", new CarFactory() },
            { "motorcycle", new MotorcycleFactory() },
            { "plane", new PlaneFactory() },
            { "bicycle", new BicycleFactory() }
        };

        Console.WriteLine("=== Демонстрация паттерна 'Фабричный метод' ===\n");

        while (true)
        {
            Console.WriteLine("Доступные типы транспорта: car, motorcycle, plane, bicycle");
            Console.Write("Введите тип транспорта (или 'exit' для выхода): ");
            string choice = Console.ReadLine()?.Trim().ToLower();

            if (choice == "exit")
                break;

            if (!factories.ContainsKey(choice))
            {
                Console.WriteLine("Неверный тип транспорта!\n");
                continue;
            }

            Console.Write("Введите модель транспорта: ");
            string model = Console.ReadLine();

            Console.Write("Введите скорость транспорта: ");
            if (!int.TryParse(Console.ReadLine(), out int speed))
            {
                Console.WriteLine("Ошибка ввода скорости!\n");
                continue;
            }

            var factory = factories[choice];
            ITransport transport = factory.CreateTransport(model, speed);

            transport.Move();
            transport.FuelUp();
            Console.WriteLine();
        }
    }
}
