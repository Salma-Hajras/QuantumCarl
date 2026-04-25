using System;

namespace QuantumCar.Engines
{
    public class ElectricEngine : BaseEngine
    {
        public override void NotifySpeed(int carSpeed)
        {
            Console.WriteLine($"Electric Engine running... Car speed = {carSpeed}, Engine speed = {Speed}");
        }
    }
}