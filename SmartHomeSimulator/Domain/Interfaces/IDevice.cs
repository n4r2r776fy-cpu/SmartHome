using System;

namespace SmartHomeSimulator.Domain.Interfaces
{
    public interface IDevice
    {
        string Id { get; }
        string Name { get; }
        bool IsOn { get; }
        void TurnOn();
        void TurnOff();
        void ExecuteCommand(string cmd);
    }
}
