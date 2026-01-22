using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JSA_Offshore_Monitoring.Monitoring
{
    public class RealTimeDashboard
    {
        private readonly JSA_AIAnalyzer _aiAnalyzer;
        private readonly IoTDeviceManager _iotManager;
        private readonly AttendanceSystem _attendanceSystem;
        
        public RealTimeDashboard()
        {
            _aiAnalyzer = new JSA_AIAnalyzer();
            _iotManager = new IoTDeviceManager();
            _attendanceSystem = new AttendanceSystem();
        }
        
        public async Task DisplayDashboardAsync()
        {
            Console.Clear();
            Console.WriteLine("=== REALTIME OFFSHORE MONITORING DASHBOARD ===");
            Console.WriteLine($"Last Update: {DateTime.Now}");
            Console.WriteLine("===============================================");
            
            // 1. Display Active JSA
            Console.WriteLine("\n[AKTIVITAS JSA SAAT INI]");
            DisplayActiveJSA();
            
            // 2. Display IoT Sensor Data
            Console.WriteLine("\n[SENSOR DATA - REAL TIME]");
            await DisplaySensorDataAsync();
            
            // 3. Display Attendance
            Console.WriteLine("\n[ABSENSI PEKERJA]");
            DisplayAttendanceStatus();
            
            // 4. Display AI Risk Assessment
            Console.WriteLine("\n[AI RISK ASSESSMENT]");
            await DisplayRiskAssessmentAsync();
            
            // 5. Display Alerts
            Console.WriteLine("\n[ALERTS & NOTIFIKASI]");
            DisplayAlerts();
        }
        
        private async Task DisplaySensorDataAsync()
        {
            var sensorData = await _iotManager.GetRealTimeDataAsync();
            
            Console.WriteLine($"Gas Level - H2S: {sensorData.GasLevels["H2S"]} ppm");
            Console.WriteLine($"Gas Level - CO: {sensorData.GasLevels["CO"]} ppm");
            Console.WriteLine($"Oxygen Level: {sensorData.GasLevels["O2"]}%");
            
            // Warning jika melebihi threshold
            if (sensorData.GasLevels["H2S"] > 10)
                Console.WriteLine("⚠️  WARNING: H2S Level Tinggi!");
        }
        
        private async Task DisplayRiskAssessmentAsync()
        {
            // Ambil JSA yang sedang aktif
            var activeJSA = GetActiveJSA();
            
            foreach (var jsa in activeJSA)
            {
                var analysis = await _aiAnalyzer.AnalyzeJSAAsync(jsa);
                Console.WriteLine($"{jsa.JobDescription}: {analysis.RiskLevel} Risk");
                Console.WriteLine($"AI Score: {analysis.ComplianceScore}/100");
            }
        }
        
        public async Task TriggerSafetyCheckAsync()
        {
            Console.WriteLine("\n=== SAFETY CHECK INITIATED ===");
            
            // 1. Check semua pekerja di site
            var workersOnSite = GetWorkersOnSite();
            Console.WriteLine($"Pekerja di site: {workersOnSite.Count}");
            
            // 2. Check PPE compliance
            foreach (var worker in workersOnSite)
            {
                var ppeCheck = await _attendanceSystem.CheckPPECompliance(worker.Image);
                if (!ppeCheck.IsCompliant)
                {
                    SendAlert($"Worker {worker.Name} tidak memenuhi PPE requirement!");
                }
            }
            
            // 3. Check environmental conditions
            var sensorData = await _iotManager.GetRealTimeDataAsync();
            if (IsDangerousCondition(sensorData))
            {
                await ExecuteEmergencyProtocol();
            }
        }
    }
}