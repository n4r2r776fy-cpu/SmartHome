using System;
using System.Threading;
using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Patterns
{
    public class EnergySaverDecorator : DeviceDecorator
    {
        private readonly TimeSpan _autoShutdown;
        private Timer? _timer;

        public EnergySaverDecorator(IDevice inner, TimeSpan autoShutdown) : base(inner)
        {
            _autoShutdown = autoShutdown;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            ResetTimer();
        }

        public override void ExecuteCommand(string cmd)
        {
            base.ExecuteCommand(cmd);
            ResetTimer();
        }

        private void ResetTimer()
        {
            _timer?.Dispose();
            _timer = new Timer(_ => {
                try { base.TurnOff(); } catch { }
            }, null, _autoShutdown, Timeout.InfiniteTimeSpan);
        }
    }
}
