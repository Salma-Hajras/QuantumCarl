using QuantumCar.Engines;
using QuantumCar.Models;
using System;

namespace QuantumCar.Factory
{
    public class CarFactory
    {
        public Car CreateCar(string type)
        {
            if (type.ToLower() == "gas")
                return new Car(new GasEngine());

            if (type.ToLower() == "electric")
                return new Car(new ElectricEngine());

            if (type.ToLower() == "hybrid")
                return new Car(new HybridEngine());

            throw new Exception("Invalid car type");
        }
    }
}