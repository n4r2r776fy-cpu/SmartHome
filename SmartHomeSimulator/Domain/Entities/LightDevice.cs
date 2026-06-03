using SmartHomeSimulator.Domain.Abstracts;

namespace SmartHomeSimulator.Domain.Entities
{
    public class LightDevice : DeviceBase
    {
        public LightDevice(string id, string name) : base(id, name) { }

        public override void ExecuteCommand(string cmd)
        {
            if (cmd.Equals("toggle", System.StringComparison.OrdinalIgnoreCase))
            {
                if (IsOn) TurnOff(); else TurnOn();
            }
        }
    }
}
