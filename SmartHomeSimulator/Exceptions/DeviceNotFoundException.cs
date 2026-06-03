using System;

namespace SmartHomeSimulator.Exceptions
{
    public class DeviceNotFoundException : Exception
    {
        public DeviceNotFoundException(string id) : base($"Device with id '{id}' not found") { }
    }
}
