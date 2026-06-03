using System;
using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Domain.Abstracts
{
    public abstract class SensorBase : ISensor
    {
        private double _value;
        public double Value => _value;
        public event EventHandler<double>? ValueChanged;

        protected void SetValue(double newValue)
        {
            if (Math.Abs(newValue - _value) < 0.0001) return;
            _value = newValue;
            ValueChanged?.Invoke(this, _value);
        }

        public abstract double ReadValue();
    }
}
