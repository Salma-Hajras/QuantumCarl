using System;

namespace QuantumCar.Engines
{
    public class HybridEngine : BaseEngine
    {
        public override void NotifySpeed(int carSpeed)
        {
            if (carSpeed < 50)
            {
                Console.WriteLine($"Hybrid Mode -> Electric Engine Active ⚡ | Car Speed = {carSpeed}");
            }
            else
            {
                Console.WriteLine($"Hybrid Mode -> Gas Engine Active ⛽ | Car Speed = {carSpeed}");
            }
        }
    }
}
