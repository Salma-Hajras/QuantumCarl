namespace QuantumCar.Engines
{
    public abstract class BaseEngine : IEngine
    {
        public int Speed { get; protected set; }

        public virtual void Increase()
        {
            Speed++;
        }

        public virtual void Decrease()
        {
            if (Speed > 0)
                Speed--;
        }

        public abstract void NotifySpeed(int carSpeed);
    }
}
