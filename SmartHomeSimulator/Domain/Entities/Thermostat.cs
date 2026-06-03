using SmartHomeSimulator.Domain.Abstracts;

namespace SmartHomeSimulator.Domain.Entities
{
    public class Thermostat : DeviceBase
    {
        public double? TargetTemperature { get; private set; }

        public Thermostat(string id, string name) : base(id, name) { }

        public void SetTarget(double temp) => TargetTemperature = temp;

        public override void ExecuteCommand(string cmd)
        {
            if (cmd.StartsWith("set:", System.StringComparison.OrdinalIgnoreCase))
            {
                var parts = cmd.Split(':');
                if (parts.Length == 2 && double.TryParse(parts[1], out var t))
                    SetTarget(t);
            }
        }
    }
}
