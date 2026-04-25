using System;

namespace QuantumCar.Engines
{
    public class GasEngine : BaseEngine
    {
        public override void NotifySpeed(int carSpeed)
        {
            Console.WriteLine($"Gas Engine running... Car speed = {carSpeed}, Engine speed = {Speed}");
        }
    }
}