using System.ComponentModel.DataAnnotations;

namespace Municipal_Service_Delivery.Models
{
    public class MunicipalBudget
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string Category { get; set; } = string.Empty;
        
        [Required]
        public decimal AllocatedAmount { get; set; }
        
        public decimal SpentAmount { get; set; } = 0;
        
        public decimal RemainingAmount => AllocatedAmount - SpentAmount;
        
        [Required]
        public int FiscalYear { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation property
        public virtual ICollection<BudgetTransaction> Transactions { get; set; } = new List<BudgetTransaction>();
    }
    
    public class BudgetTransaction
    {
        public int Id { get; set; }
        
        [Required]
        public int BudgetId { get; set; }
        
        public int? ServiceRequestId { get; set; }
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public TransactionType Type { get; set; }
        
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        
        [StringLength(100)]
        public string? ReferenceNumber { get; set; }
        
        // Navigation properties
        public virtual MunicipalBudget Budget { get; set; } = null!;
        public virtual ServiceRequest? ServiceRequest { get; set; }
    }
    
    public enum TransactionType
    {
        Allocation,
        Expenditure,
        Adjustment,
        Refund
    }
}
