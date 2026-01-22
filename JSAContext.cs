using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace JSA_Offshore_Monitoring.Core
{
    public class JSADbContext : DbContext
    {
        public DbSet<JSAForm> JSAForms { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<IOTDevice> IOTDevices { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<SafetyIncident> SafetyIncidents { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer("Server=localhost;Database=JSAOffshore;Trusted_Connection=true");
    }

    public class JSAForm
    {
        [Key]
        public int JSAId { get; set; }
        public string JobDescription { get; set; }
        public string Location { get; set; }
        public string PotentialHazards { get; set; }
        public string SafetyMeasures { get; set; }
        public string RiskLevel { get; set; } // Low, Medium, High
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }
        public List<Worker> AssignedWorkers { get; set; }
        
        // AI Analysis Fields
        public string AI_RiskAssessment { get; set; }
        public double AI_RiskScore { get; set; }
        public List<string> AI_Recommendations { get; set; }
    }

    public class Worker
    {
        [Key]
        public int WorkerId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string RFID_Tag { get; set; }
        public byte[] FaceEmbedding { get; set; } // Untuk face recognition
        public string Status { get; set; } // On-duty, Off-duty, On-break
    }
}