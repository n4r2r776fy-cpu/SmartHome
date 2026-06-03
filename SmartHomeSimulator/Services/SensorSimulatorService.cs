using System.Threading;
using System.Threading.Tasks;
using SmartHomeSimulator.Domain.Interfaces;

namespace SmartHomeSimulator.Services
{
    public class SensorSimulatorService
    {
        private readonly ISensor _sensor;
        private readonly CancellationTokenSource _cts = new();

        public SensorSimulatorService(ISensor sensor)
        {
            _sensor = sensor;
        }

        public void Start()
        {
            Task.Run(() => RunLoop());
        }

        private void RunLoop()
        {
            while (!_cts.IsCancellationRequested)
            {
                try
                {
                    _sensor.ReadValue();
                }
                catch { }
                Thread.Sleep(1000);
            }
        }

        public void Stop() => _cts.Cancel();
    }
}
