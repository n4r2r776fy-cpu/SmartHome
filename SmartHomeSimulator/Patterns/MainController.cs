using System;
using System.Linq;
using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Patterns
{
    public class MainController
    {
        private readonly IRepository<IDevice> _deviceRepo;
        private readonly object _lock = new();
        private bool _suppressActions = false;

        public MainController(IRepository<IDevice> deviceRepo)
        {
            _deviceRepo = deviceRepo;
        }

        public void SubscribeToSensor(ISensor sensor)
        {
            sensor.ValueChanged += Sensor_ValueChanged;
        }

        private void Sensor_ValueChanged(object? sender, double newValue)
        {
            if (_suppressActions) return;

            lock (_lock)
            {
                _suppressActions = true;
                try
                {
                    // Example policy: if temperature drops below 16°C, turn on thermostat; above 24°C, turn off
                    if (newValue < 16)
                    {
                        var thermostat = _deviceRepo.GetAll().FirstOrDefault(d => d is SmartHomeSimulator.Domain.Entities.Thermostat);
                        thermostat?.TurnOn();
                    }
                    else if (newValue > 24)
                    {
                        var lights = _deviceRepo.GetAll().Where(d => d is SmartHomeSimulator.Domain.Entities.LightDevice);
                        foreach (var l in lights) l.TurnOff();
                    }
                }
                finally
                {
                    _suppressActions = false;
                }
            }
        }
    }
}
