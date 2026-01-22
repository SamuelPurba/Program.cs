using System;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Microsoft.ML;

namespace JSA_Offshore_Monitoring.AI
{
    public class JSA_AIAnalyzer
    {
        private readonly MLContext _mlContext;
        
        public JSA_AIAnalyzer()
        {
            _mlContext = new MLContext();
        }
        
        // Analisis risiko menggunakan ML.NET
        public async Task<RiskAnalysisResult> AnalyzeJSAAsync(JSAForm jsaForm)
        {
            var result = new RiskAnalysisResult();
            
            // 1. Text Analysis untuk hazard identification
            result.RiskLevel = await AnalyzeTextRisk(jsaForm.PotentialHazards);
            
            // 2. Predictive Analysis berdasarkan historical data
            result.PredictedIncidents = await PredictIncidents(jsaForm);
            
            // 3. NLP untuk compliance checking
            result.ComplianceScore = await CheckSafetyCompliance(jsaForm.SafetyMeasures);
            
            // 4. Computer Vision untuk site condition analysis (jika ada gambar)
            if (!string.IsNullOrEmpty(jsaForm.SiteImagePath))
            {
                result.ImageAnalysis = await AnalyzeSiteImage(jsaForm.SiteImagePath);
            }
            
            return result;
        }
        
        private async Task<string> AnalyzeTextRisk(string hazardsText)
        {
            // Menggunakan Azure Cognitive Services atau lokal ML model
            try
            {
                var client = new HttpClient();
                var requestData = new
                {
                    text = hazardsText,
                    language = "id"
                };
                
                var response = await client.PostAsync(
                    "https://api.cognitive.microsoft.com/text/analytics/v3.0/sentiment",
                    new StringContent(JsonConvert.SerializeObject(requestData), 
                    Encoding.UTF8, "application/json"));
                
                // Parsing response
                return "High"; // Placeholder
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AI Analysis Error: {ex.Message}");
                return "Medium";
            }
        }
        
        // AI untuk rekomendasi safety improvement
        public List<string> GenerateSafetyRecommendations(JSAForm jsaForm)
        {
            var recommendations = new List<string>();
            
            // Logic berdasarkan pattern recognition
            if (jsaForm.RiskLevel == "High")
            {
                recommendations.Add("Wajib menggunakan full PPE (Personal Protective Equipment)");
                recommendations.Add("Perlu safety officer standby di lokasi");
                recommendations.Add("Lakukan briefing safety setiap 2 jam");
                recommendations.Add("Siapkan emergency response team");
            }
            
            // IoT Integration recommendation
            recommendations.Add("Deploy gas detector di area kerja");
            recommendations.Add("Monitor heart rate pekerja dengan wearable device");
            
            return recommendations;
        }
    }
    
    public class RiskAnalysisResult
    {
        public string RiskLevel { get; set; }
        public double ComplianceScore { get; set; }
        public int PredictedIncidents { get; set; }
        public string ImageAnalysis { get; set; }
        public DateTime AnalysisTimestamp { get; set; }
    }
}