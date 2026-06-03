using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Domain.Abstracts
{
    public abstract class DeviceBase : IDevice
    {
        public string Id { get; protected set; }
        public string Name { get; protected set; }
        public bool IsOn { get; protected set; }

        protected DeviceBase(string id, string name)
        {
            Id = id;
            Name = name;
            IsOn = false;
        }

        public virtual void TurnOn() => IsOn = true;
        public virtual void TurnOff() => IsOn = false;
        public abstract void ExecuteCommand(string cmd);
    }
}
