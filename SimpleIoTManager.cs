using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JSAMonitoringOffshore.IoT
{
    public class SimpleIoTManager
    {
        private Dictionary<string, double> _simulatedSensors;
        
        public SimpleIoTManager()
        {
            _simulatedSensors = new Dictionary<string, double>
            {
                { "H2S", 2.5 },
                { "CO", 15.0 },
                { "O2", 20.8 },
                { "Temperature", 28.5 },
                { "Humidity", 65.0 }
            };
        }
        
        public async Task<Dictionary<string, double>> GetSensorDataAsync()
        {
            // Simulate sensor reading delay
            await Task.Delay(100);
            
            // Add some random variation
            var random = new Random();
            var data = new Dictionary<string, double>();
            
            foreach (var sensor in _simulatedSensors)
            {
                var variation = (random.NextDouble() - 0.5) * 2.0;
                data[sensor.Key] = Math.Round(sensor.Value + variation, 2);
            }
            
            return data;
        }
        
        public void CheckThresholds(Dictionary<string, double> data)
        {
            var thresholds = new Dictionary<string, double>
            {
                { "H2S", 10.0 },
                { "CO", 50.0 },
                { "O2", 19.5 }
            };
            
            foreach (var threshold in thresholds)
            {
                if (data.ContainsKey(threshold.Key) && data[threshold.Key] > threshold.Value)
                {
                    Console.WriteLine($"⚠️ ALERT: {threshold.Key} level high: {data[threshold.Key]}");
                }
            }
        }
    }
}