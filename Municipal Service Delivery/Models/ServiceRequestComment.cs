using System.ComponentModel.DataAnnotations;

namespace Municipal_Service_Delivery.Models
{
    public class ServiceRequestComment
    {
        public int Id { get; set; }
        
        [Required]
        public int ServiceRequestId { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;
        
        [EmailAddress]
        [StringLength(100)]
        public string? AuthorEmail { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public bool IsInternal { get; set; } = false; // For internal municipal comments
        
        // Navigation property
        public virtual ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
