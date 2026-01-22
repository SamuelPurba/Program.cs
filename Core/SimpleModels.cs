using System;
using System.Collections.Generic;

namespace JSAMonitoringOffshore.Core
{
    // Simple POCO classes without EF for now
    public class JSAForm
    {
        public int Id { get; set; }
        public string JobDescription { get; set; }
        public string Location { get; set; }
        public string Hazards { get; set; }
        public List<string> SafetyMeasures { get; set; }
        public string RiskLevel { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    
    public class Worker
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
    }
    
    public class SensorData
    {
        public DateTime Timestamp { get; set; }
        public Dictionary<string, double> GasLevels { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
    }
}