using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Patterns
{
    public abstract class DeviceDecorator : IDevice
    {
        protected readonly IDevice _inner;
        public DeviceDecorator(IDevice inner) => _inner = inner;

        public virtual string Id => _inner.Id;
        public virtual string Name => _inner.Name;
        public virtual bool IsOn => _inner.IsOn;
        public virtual void TurnOn() => _inner.TurnOn();
        public virtual void TurnOff() => _inner.TurnOff();
        public virtual void ExecuteCommand(string cmd) => _inner.ExecuteCommand(cmd);
    }
}
