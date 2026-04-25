namespace QuantumCar.Engines
{
    public interface IEngine
    {
        int Speed { get; }

        void Increase();
        void Decrease();

        void NotifySpeed(int carSpeed);
    }
}