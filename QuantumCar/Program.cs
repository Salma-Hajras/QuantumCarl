using QuantumCar.Engines;
using QuantumCar.Factory;
using QuantumCar.Models;
using System;

namespace QuantumCar
{
    class Program
    {
        static void Main(string[] args)
        {
            var factory = new CarFactory();

            // Create car
            Car car = factory.CreateCar("hybrid");

            // Start
            car.Start();

            // Test movement
            car.Accelerate();
            car.Accelerate();
            car.Accelerate();

            car.Brake();

            // Change engine dynamically
            car.ChangeEngine(new GasEngine());
            car.Accelerate();

            car.Stop();

            Console.WriteLine("Done 🚗🔥");
        }
    }
}