using System;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client;

namespace JSA_Offshore_Monitoring.IoT
{
    public class IoTDeviceManager
    {
        private IMqttClient _mqttClient;
        private readonly List<IoTDevice> _connectedDevices;
        
        public IoTDeviceManager()
        {
            _connectedDevices = new List<IoTDevice>();
        }
        
        public async Task InitializeIoTAsync()
        {
            // Setup MQTT Client untuk komunikasi dengan sensor
            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient();
            
            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("iot.offshore-platform.com", 1883)
                .WithClientId("JSA-Monitoring-System")
                .Build();
            
            await _mqttClient.ConnectAsync(options);
            
            // Subscribe ke topic sensor
            await _mqttClient.SubscribeAsync("offshore/sensors/#");
            
            Console.WriteLine("IoT System Connected");
        }
        
        public void RegisterDevices()
        {
            // Device types di offshore
            var devices = new List<IoTDevice>
            {
                new GasDetector { DeviceId = "GD-001", Location = "Deck-A" },
                new WearableDevice { DeviceId = "WD-001", WorkerId = 101 },
                new EnvironmentalSensor { DeviceId = "ES-001", Location = "Helipad" },
                new ProximitySensor { DeviceId = "PS-001", Location = "Crane-Operation" },
                new HeartRateMonitor { DeviceId = "HRM-001", WorkerId = 102 }
            };
            
            _connectedDevices.AddRange(devices);
        }
        
        public async Task<SensorData> GetRealTimeDataAsync()
        {
            var sensorData = new SensorData
            {
                Timestamp = DateTime.Now,
                GasLevels = await ReadGasSensorsAsync(),
                WeatherConditions = await ReadWeatherStationAsync(),
                WorkerVitals = await ReadWearableDevicesAsync(),
                EquipmentStatus = await ReadEquipmentSensorsAsync()
            };
            
            // Check threshold & trigger alert jika perlu
            CheckSafetyThresholds(sensorData);
            
            return sensorData;
        }
        
        private async Task<Dictionary<string, double>> ReadGasSensorsAsync()
        {
            // Simulasi reading dari gas detector
            return new Dictionary<string, double>
            {
                { "H2S", 2.5 },  // ppm
                { "CO", 15.0 },
                { "O2", 20.8 },
                { "LEL", 10.0 }  // Lower Explosive Limit
            };
        }
    }
    
    public abstract class IoTDevice
    {
        public string DeviceId { get; set; }
        public string DeviceType { get; set; }
        public string Status { get; set; }
        public DateTime LastUpdated { get; set; }
        public abstract Task<object> ReadDataAsync();
    }
    
    public class GasDetector : IoTDevice
    {
        public string Location { get; set; }
        public double GasLevel { get; set; }
        
        public override async Task<object> ReadDataAsync()
        {
            // Simulasi membaca data sensor
            await Task.Delay(100);
            return new { GasLevel = new Random().NextDouble() * 100 };
        }
    }
    
    public class SensorData
    {
        public DateTime Timestamp { get; set; }
        public Dictionary<string, double> GasLevels { get; set; }
        public Dictionary<string, object> WeatherConditions { get; set; }
        public List<WorkerVital> WorkerVitals { get; set; }
        public Dictionary<string, string> EquipmentStatus { get; set; }
        public List<Alert> ActiveAlerts { get; set; }
    }
}