using QuantumCar.Engines;
using System;

namespace QuantumCar.Models
{
    public class Car
    {
        private IEngine engine;

        public int Speed { get; private set; }

        public Car(IEngine engine)
        {
            this.engine = engine;
            Speed = 0;
        }

        public void Start()
        {
            Speed = 0;
            Console.WriteLine("Car Started 🚗");
            engine.NotifySpeed(Speed);
        }

        public void Stop()
        {
            Speed = 0;
            Console.WriteLine("Car Stopped 🛑");
            engine.NotifySpeed(Speed);
        }

        public void Accelerate()
        {
            if (Speed < 200)
            {
                Speed += 20;
                Console.WriteLine($"Accelerating... Speed = {Speed}");
                engine.NotifySpeed(Speed);
            }
        }

        public void Brake()
        {
            if (Speed > 0)
            {
                Speed -= 20;
                Console.WriteLine($"Braking... Speed = {Speed}");
                engine.NotifySpeed(Speed);
            }
        }

        public void ChangeEngine(IEngine newEngine)
        {
            engine = newEngine;
            Console.WriteLine("Engine Changed 🔧");
            engine.NotifySpeed(Speed);
        }
    }
}