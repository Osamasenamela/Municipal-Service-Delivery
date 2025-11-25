using System.ComponentModel.DataAnnotations;

namespace Municipal_Service_Delivery.Models
{
    public class ServiceRequestImage
    {
        public int Id { get; set; }
        
        [Required]
        public int ServiceRequestId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string FilePath { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Caption { get; set; }
        
        public DateTime UploadedDate { get; set; } = DateTime.Now;
        
        public long FileSize { get; set; }
        
        [StringLength(50)]
        public string ContentType { get; set; } = string.Empty;
        
        // Navigation property
        public virtual ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
