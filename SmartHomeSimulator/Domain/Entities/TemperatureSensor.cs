using System;
using System.Threading;
using SmartHomeSimulator.Domain.Abstracts;

namespace SmartHomeSimulator.Domain.Entities
{
    public class TemperatureSensor : SensorBase
    {
        private readonly Random _rnd = new();

        public override double ReadValue()
        {
            // Simple retry policy for transient read errors
            const int maxAttempts = 3;
            int attempt = 0;
            while (true)
            {
                attempt++;
                try
                {
                    // simulate transient failure randomly
                    if (_rnd.NextDouble() < 0.15 && attempt < maxAttempts)
                        throw new InvalidOperationException("Transient read error");

                    var newValue = Math.Round(15 + _rnd.NextDouble() * 10, 2); // 15..25°C
                    SetValue(newValue);
                    return newValue;
                }
                catch
                {
                    if (attempt >= maxAttempts) throw;
                    Thread.Sleep(200); // backoff
                }
            }
        }
    }
}
