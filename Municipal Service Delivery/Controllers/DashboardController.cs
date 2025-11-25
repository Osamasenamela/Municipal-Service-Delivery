using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Municipal_Service_Delivery.Data;
using Municipal_Service_Delivery.Models;

namespace Municipal_Service_Delivery.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardData = new DashboardViewModel
            {
                TotalRequests = await _context.ServiceRequests.CountAsync(),
                PendingRequests = await _context.ServiceRequests.CountAsync(sr => sr.Status == RequestStatus.Submitted),
                InProgressRequests = await _context.ServiceRequests.CountAsync(sr => sr.Status == RequestStatus.InProgress),
                CompletedRequests = await _context.ServiceRequests.CountAsync(sr => sr.Status == RequestStatus.Completed),
                CriticalRequests = await _context.ServiceRequests.CountAsync(sr => sr.Priority == Priority.Critical),
                
                RecentRequests = await _context.ServiceRequests
                    .Include(sr => sr.Images)
                    .OrderByDescending(sr => sr.CreatedDate)
                    .Take(10)
                    .ToListAsync(),
                
                RequestsByType = await _context.ServiceRequests
                    .GroupBy(sr => sr.Type)
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .ToListAsync<dynamic>(),
                
                RequestsByStatus = await _context.ServiceRequests
                    .GroupBy(sr => sr.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToListAsync<dynamic>()
            };

            return View(dashboardData);
        }

        public async Task<IActionResult> Budget()
        {
            var budgetData = await _context.MunicipalBudgets
                .Include(mb => mb.Transactions)
                .Where(mb => mb.IsActive)
                .ToListAsync();

            var budgetViewModel = new BudgetViewModel
            {
                Budgets = budgetData,
                TotalAllocated = budgetData.Sum(b => b.AllocatedAmount),
                TotalSpent = budgetData.Sum(b => b.SpentAmount),
                TotalRemaining = budgetData.Sum(b => b.RemainingAmount)
            };

            return View(budgetViewModel);
        }

        public async Task<IActionResult> Analytics()
        {
            var analyticsData = new AnalyticsViewModel
            {
                AverageResolutionTime = await CalculateAverageResolutionTime(),
                RequestsByMonth = await GetRequestsByMonth(),
                TopIssueTypes = await GetTopIssueTypes(),
                BudgetUtilization = await GetBudgetUtilization()
            };

            return View(analyticsData);
        }

        private async Task<double> CalculateAverageResolutionTime()
        {
            var completedRequests = await _context.ServiceRequests
                .Where(sr => sr.Status == RequestStatus.Completed && sr.ResolvedDate.HasValue)
                .ToListAsync();

            if (!completedRequests.Any())
                return 0;

            var totalDays = completedRequests.Sum(sr => (sr.ResolvedDate!.Value - sr.CreatedDate).TotalDays);
            return totalDays / completedRequests.Count;
        }

        private async Task<List<MonthlyRequestData>> GetRequestsByMonth()
        {
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            
            return await _context.ServiceRequests
                .Where(sr => sr.CreatedDate >= sixMonthsAgo)
                .GroupBy(sr => new { sr.CreatedDate.Year, sr.CreatedDate.Month })
                .Select(g => new MonthlyRequestData
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();
        }

        private async Task<List<IssueTypeData>> GetTopIssueTypes()
        {
            return await _context.ServiceRequests
                .GroupBy(sr => sr.Type)
                .Select(g => new IssueTypeData
                {
                    Type = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();
        }

        private async Task<List<BudgetUtilizationData>> GetBudgetUtilization()
        {
            return await _context.MunicipalBudgets
                .Where(mb => mb.IsActive)
                .Select(mb => new BudgetUtilizationData
                {
                    Department = mb.Department,
                    Category = mb.Category,
                    AllocatedAmount = mb.AllocatedAmount,
                    SpentAmount = mb.SpentAmount,
                    UtilizationPercentage = (mb.SpentAmount / mb.AllocatedAmount) * 100
                })
                .ToListAsync();
        }
    }

    public class DashboardViewModel
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int CriticalRequests { get; set; }
        public List<ServiceRequest> RecentRequests { get; set; } = new();
        public List<dynamic> RequestsByType { get; set; } = new();
        public List<dynamic> RequestsByStatus { get; set; } = new();
    }

    public class BudgetViewModel
    {
        public List<MunicipalBudget> Budgets { get; set; } = new();
        public decimal TotalAllocated { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalRemaining { get; set; }
    }

    public class AnalyticsViewModel
    {
        public double AverageResolutionTime { get; set; }
        public List<MonthlyRequestData> RequestsByMonth { get; set; } = new();
        public List<IssueTypeData> TopIssueTypes { get; set; } = new();
        public List<BudgetUtilizationData> BudgetUtilization { get; set; } = new();
    }

    public class MonthlyRequestData
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Count { get; set; }
    }

    public class IssueTypeData
    {
        public ServiceType Type { get; set; }
        public int Count { get; set; }
    }

    public class BudgetUtilizationData
    {
        public string Department { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal AllocatedAmount { get; set; }
        public decimal SpentAmount { get; set; }
        public decimal UtilizationPercentage { get; set; }
    }
}
