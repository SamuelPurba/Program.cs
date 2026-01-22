using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OffshoreJSASimple
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("  SIMPLE OFFSHORE JSA MONITORING SYSTEM  ");
            Console.WriteLine("==========================================");
            
            var system = new OffshoreMonitoringSystem();
            await system.RunAsync();
        }
    }
    
    public class OffshoreMonitoringSystem
    {
        private List<JSA> _jsaRecords;
        private List<Worker> _workers;
        private Dictionary<string, double> _sensorData;
        
        public OffshoreMonitoringSystem()
        {
            InitializeData();
        }
        
        private void InitializeData()
        {
            // Initialize workers
            _workers = new List<Worker>
            {
                new Worker { Id = 1, Name = "Budi Santoso", Position = "Rigger", Department = "Construction" },
                new Worker { Id = 2, Name = "Agus Wijaya", Position = "Welder", Department = "Fabrication" },
                new Worker { Id = 3, Name = "Siti Nurhaliza", Position = "Safety Officer", Department = "HSE" },
                new Worker { Id = 4, Name = "Ahmad Fauzi", Position = "Electrician", Department = "Electrical" }
            };
            
            // Initialize JSA records
            _jsaRecords = new List<JSA>
            {
                new JSA 
                { 
                    Id = 1, 
                    JobDescription = "Welding on Deck A", 
                    Location = "Production Deck",
                    RiskLevel = "High",
                    AssignedWorkers = new List<int> { 1, 2 }
                },
                new JSA 
                { 
                    Id = 2, 
                    JobDescription = "Electrical Maintenance", 
                    Location = "Control Room",
                    RiskLevel = "Medium",
                    AssignedWorkers = new List<int> { 4 }
                }
            };
            
            // Initialize sensor data
            _sensorData = new Dictionary<string, double>
            {
                { "Gas_H2S", 2.5 },
                { "Gas_CO", 15.0 },
                { "Wind_Speed", 8.5 },
                { "Temperature", 32.0 }
            };
        }
        
        public async Task RunAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n=== OFFSHORE MONITORING ===");
                Console.WriteLine("1. View Active JSA");
                Console.WriteLine("2. Worker Attendance");
                Console.WriteLine("3. Sensor Monitoring");
                Console.WriteLine("4. Risk Analysis");
                Console.WriteLine("5. Exit");
                Console.Write("\nSelect: ");
                
                var choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        ViewActiveJSA();
                        break;
                    case "2":
                        await TakeAttendanceAsync();
                        break;
                    case "3":
                        MonitorSensors();
                        break;
                    case "4":
                        AnalyzeRisks();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
                
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
        
        private void ViewActiveJSA()
        {
            Console.WriteLine("\n=== ACTIVE JSA ===");
            foreach (var jsa in _jsaRecords)
            {
                Console.WriteLine($"\nJSA #{jsa.Id}: {jsa.JobDescription}");
                Console.WriteLine($"Location: {jsa.Location}");
                Console.WriteLine($"Risk Level: {jsa.RiskLevel}");
                Console.WriteLine("Assigned Workers:");
                
                foreach (var workerId in jsa.AssignedWorkers)
                {
                    var worker = _workers.FirstOrDefault(w => w.Id == workerId);
                    if (worker != null)
                        Console.WriteLine($"  - {worker.Name} ({worker.Position})");
                }
                
                // Simple AI Risk Assessment
                var riskScore = CalculateRiskScore(jsa);
                Console.WriteLine($"AI Risk Score: {riskScore}/100");
                
                if (riskScore > 70)
                    Console.WriteLine("⚠️  HIGH RISK - Extra precautions needed!");
            }
        }
        
        private async Task TakeAttendanceAsync()
        {
            Console.WriteLine("\n=== WORKER ATTENDANCE ===");
            
            // Simple face recognition simulation
            foreach (var worker in _workers)
            {
                Console.Write($"Is {worker.Name} present? (Y/N): ");
                var response = Console.ReadLine()?.ToUpper();
                
                if (response == "Y")
                {
                    worker.IsPresent = true;
                    worker.CheckInTime = DateTime.Now;
                    Console.WriteLine($"✅ {worker.Name} checked in at {worker.CheckInTime:HH:mm}");
                }
                else
                {
                    worker.IsPresent = false;
                    Console.WriteLine($"❌ {worker.Name} is absent");
                }
                
                // Simulate processing delay
                await Task.Delay(300);
            }
            
            var presentCount = _workers.Count(w => w.IsPresent);
            Console.WriteLine($"\n📊 Attendance Summary: {presentCount}/{_workers.Count} workers present");
        }
        
        private void MonitorSensors()
        {
            Console.WriteLine("\n=== SENSOR MONITORING ===");
            
            // Simulate sensor data changes
            var random = new Random();
            foreach (var key in _sensorData.Keys.ToList())
            {
                var variation = (random.NextDouble() - 0.5) * 5.0;
                _sensorData[key] = Math.Round(_sensorData[key] + variation, 2);
            }
            
            // Display sensor data
            Console.WriteLine("Real-time Sensor Data:");
            Console.WriteLine("======================");
            
            foreach (var sensor in _sensorData)
            {
                Console.Write($"{sensor.Key}: {sensor.Value}");
                
                // Check thresholds
                if (sensor.Key.Contains("Gas"))
                {
                    if (sensor.Value > 10.0)
                        Console.Write(" ⚠️ HIGH");
                    else if (sensor.Value > 5.0)
                        Console.Write(" ⚠️ MEDIUM");
                    else
                        Console.Write(" ✅ NORMAL");
                }
                
                Console.WriteLine();
            }
        }
        
        private void AnalyzeRisks()
        {
            Console.WriteLine("\n=== AI RISK ANALYSIS ===");
            
            foreach (var jsa in _jsaRecords)
            {
                var riskFactors = new List<string>();
                
                // Analyze based on job type
                if (jsa.JobDescription.Contains("Welding"))
                    riskFactors.Add("Fire hazard");
                
                if (jsa.JobDescription.Contains("Electrical"))
                    riskFactors.Add("Electrical shock");
                
                if (jsa.Location.Contains("Deck"))
                    riskFactors.Add("Fall from height");
                
                // Check weather impact
                if (_sensorData["Wind_Speed"] > 10.0)
                    riskFactors.Add("High wind conditions");
                
                // Generate recommendations
                Console.WriteLine($"\nJSA #{jsa.Id}: {jsa.JobDescription}");
                Console.WriteLine($"Risk Factors: {string.Join(", ", riskFactors)}");
                
                if (riskFactors.Count > 0)
                {
                    Console.WriteLine("AI Recommendations:");
                    foreach (var factor in riskFactors)
                    {
                        Console.WriteLine($"  - {GetRecommendation(factor)}");
                    }
                }
            }
        }
        
        private double CalculateRiskScore(JSA jsa)
        {
            double score = 0;
            
            if (jsa.RiskLevel == "High") score += 70;
            if (jsa.RiskLevel == "Medium") score += 50;
            if (jsa.RiskLevel == "Low") score += 30;
            
            // Add weather impact
            if (_sensorData["Wind_Speed"] > 10.0) score += 15;
            if (_sensorData["Gas_H2S"] > 5.0) score += 20;
            
            return Math.Min(score, 100);
        }
        
        private string GetRecommendation(string riskFactor)
        {
            return riskFactor switch
            {
                "Fire hazard" => "Keep fire extinguisher within 10m radius",
                "Electrical shock" => "Use insulated tools and PPE",
                "Fall from height" => "Wear safety harness at all times",
                "High wind conditions" => "Secure loose materials and equipment",
                _ => "Follow standard safety procedures"
            };
        }
    }
    
    // Data Models
    public class JSA
    {
        public int Id { get; set; }
        public string JobDescription { get; set; }
        public string Location { get; set; }
        public string RiskLevel { get; set; }
        public List<int> AssignedWorkers { get; set; }
    }
    
    public class Worker
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public bool IsPresent { get; set; }
        public DateTime? CheckInTime { get; set; }
    }
}