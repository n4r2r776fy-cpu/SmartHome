namespace SmartHomeSimulator.DTOs
{
    public class DeviceDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsOn { get; set; }
    }

    public class SensorDTO
    {
        public string Type { get; set; } = string.Empty;
        public double Value { get; set; }
    }

    public class SmartHomeStateDTO
    {
        public System.Collections.Generic.List<DeviceDTO> Devices { get; set; } = new();
        public System.Collections.Generic.List<SensorDTO> Sensors { get; set; } = new();
    }
}
