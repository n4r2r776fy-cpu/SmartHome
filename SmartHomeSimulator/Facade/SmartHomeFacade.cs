using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SmartHomeSimulator.Domain.Entities;
using SmartHomeSimulator.Domain.Interfaces;
using SmartHomeSimulator.Exceptions;
using SmartHomeSimulator.Patterns;
using SmartHomeSimulator.Repositories;

namespace SmartHomeSimulator.Facade
{
    public class SmartHomeStateDTO
    {
        public List<object> Devices { get; set; } = new();
        public List<object> Sensors { get; set; } = new();
    }

    public class SmartHomeFacade
    {
        private readonly IRepository<IDevice> _deviceRepo = new InMemoryRepository<IDevice>();
        private readonly IRepository<ISensor> _sensorRepo = new InMemoryRepository<ISensor>();
        private readonly MainController _controller;
        private readonly string _configPath;

        public SmartHomeFacade()
        {
            _controller = new MainController(_deviceRepo);
            _configPath = Path.Combine(AppContext.BaseDirectory, "config.json");

            // seed a couple devices and sensors
            var light = new LightDevice("light-1", "Living Room Light");
            var thermostat = new Thermostat("thermo-1", "Main Thermostat");
            _deviceRepo.Add(light);
            _deviceRepo.Add(thermostat);

            var tempSensor = new TemperatureSensor();
            _sensorRepo.Add(tempSensor);
        }

        public void StartSystem()
        {
            // subscribe controller to sensors
            foreach (var s in _sensorRepo.GetAll())
            {
                _controller.SubscribeToSensor(s);
            }

            // optionally restore state
            LoadState();
        }

        public void ShutdownAll()
        {
            foreach (var d in _deviceRepo.GetAll()) d.TurnOff();
            SaveState();
        }

        public SmartHomeStateDTO GetStatusReport()
        {
            var dto = new SmartHomeStateDTO();
            dto.Devices.AddRange(_deviceRepo.GetAll().Select(d => new { d.Id, d.Name, d.IsOn }));
            dto.Sensors.AddRange(_sensorRepo.GetAll().Select(s => new { s.Value, Type = s.GetType().Name }));
            return dto;
        }

        public object ToggleDevice(string id)
        {
            var device = _deviceRepo.GetById(id);
            if (device == null) throw new DeviceNotFoundException(id);
            if (device.IsOn) device.TurnOff(); else device.TurnOn();
            SaveState();
            return new { device.Id, device.IsOn };
        }

        private void SaveState()
        {
            var state = GetStatusReport();
            var opts = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_configPath, JsonSerializer.Serialize(state, opts));
        }

        private void LoadState()
        {
            if (!File.Exists(_configPath)) return;
            try
            {
                var text = File.ReadAllText(_configPath);
                var state = JsonSerializer.Deserialize<SmartHomeStateDTO>(text);
                // best-effort restoration omitted for brevity
            }
            catch { }
        }
    }
}
