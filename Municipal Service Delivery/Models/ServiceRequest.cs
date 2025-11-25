using System.ComponentModel.DataAnnotations;

namespace Municipal_Service_Delivery.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public ServiceType Type { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;
        
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        
        [Required]
        public RequestStatus Status { get; set; } = RequestStatus.Submitted;
        
        [Required]
        public Priority Priority { get; set; } = Priority.Medium;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        
        [StringLength(100)]
        public string ReporterName { get; set; } = string.Empty;
        
        [EmailAddress]
        [StringLength(100)]
        public string ReporterEmail { get; set; } = string.Empty;
        
        [Phone]
        [StringLength(20)]
        public string ReporterPhone { get; set; } = string.Empty;
        
        public string? AssignedTo { get; set; }
        public string? ResolutionNotes { get; set; }
        
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        
        // Navigation properties
        public virtual ICollection<ServiceRequestImage> Images { get; set; } = new List<ServiceRequestImage>();
        public virtual ICollection<ServiceRequestComment> Comments { get; set; } = new List<ServiceRequestComment>();
    }
    
    public enum ServiceType
    {
        Pothole,
        WaterLeak,
        PowerFault,
        StreetLight,
        TrafficSignal,
        GarbageCollection,
        Other
    }
    
    public enum RequestStatus
    {
        Submitted,
        UnderReview,
        InProgress,
        Completed,
        Cancelled,
        Rejected
    }
    
    public enum Priority
    {
        Low,
        Medium,
        High,
        Critical
    }
}
