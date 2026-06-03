using System;

namespace SmartHomeSimulator.Domain.Interfaces
{
    public interface ISensor
    {
        double Value { get; }
        event EventHandler<double>? ValueChanged;
        double ReadValue();
    }
}
