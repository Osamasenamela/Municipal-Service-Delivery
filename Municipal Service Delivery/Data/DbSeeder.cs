using Microsoft.EntityFrameworkCore;
using Municipal_Service_Delivery.Models;

namespace Municipal_Service_Delivery.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Check if data already exists
            if (await context.ServiceRequests.AnyAsync())
            {
                return; // Data already seeded
            }

            // Seed Municipal Budgets
            var budgets = new List<MunicipalBudget>
            {
                new MunicipalBudget
                {
                    Department = "Public Works",
                    Category = "Road Maintenance",
                    AllocatedAmount = 500000m,
                    SpentAmount = 125000m,
                    FiscalYear = 2024,
                    Description = "Budget for road repairs and maintenance",
                    IsActive = true
                },
                new MunicipalBudget
                {
                    Department = "Water Services",
                    Category = "Infrastructure",
                    AllocatedAmount = 300000m,
                    SpentAmount = 75000m,
                    FiscalYear = 2024,
                    Description = "Water infrastructure maintenance and repairs",
                    IsActive = true
                },
                new MunicipalBudget
                {
                    Department = "Electrical Services",
                    Category = "Street Lighting",
                    AllocatedAmount = 200000m,
                    SpentAmount = 45000m,
                    FiscalYear = 2024,
                    Description = "Street lighting maintenance and repairs",
                    IsActive = true
                },
                new MunicipalBudget
                {
                    Department = "Waste Management",
                    Category = "Collection Services",
                    AllocatedAmount = 150000m,
                    SpentAmount = 30000m,
                    FiscalYear = 2024,
                    Description = "Garbage collection and waste management",
                    IsActive = true
                }
            };

            context.MunicipalBudgets.AddRange(budgets);
            await context.SaveChangesAsync();

            // Seed Service Requests
            var serviceRequests = new List<ServiceRequest>
            {
                new ServiceRequest
                {
                    Title = "Large pothole on Main Street",
                    Description = "There's a significant pothole on Main Street near the intersection with Oak Avenue. It's causing damage to vehicles and is a safety hazard.",
                    Type = ServiceType.Pothole,
                    Location = "Main Street, near Oak Avenue intersection",
                    Latitude = -26.2041,
                    Longitude = 28.0473,
                    Status = RequestStatus.InProgress,
                    Priority = Priority.High,
                    ReporterName = "John Smith",
                    ReporterEmail = "john.smith@email.com",
                    ReporterPhone = "+27 82 123 4567",
                    AssignedTo = "Public Works Department",
                    EstimatedCost = 2500m,
                    ActualCost = 2200m,
                    CreatedDate = DateTime.Now.AddDays(-5),
                    UpdatedDate = DateTime.Now.AddDays(-1)
                },
                new ServiceRequest
                {
                    Title = "Water leak in residential area",
                    Description = "Water is leaking from a broken pipe in the residential area. The leak has been ongoing for 3 days and is wasting water.",
                    Type = ServiceType.WaterLeak,
                    Location = "123 Residential Street, Suburb",
                    Latitude = -26.2051,
                    Longitude = 28.0483,
                    Status = RequestStatus.Completed,
                    Priority = Priority.Critical,
                    ReporterName = "Sarah Johnson",
                    ReporterEmail = "sarah.johnson@email.com",
                    ReporterPhone = "+27 83 234 5678",
                    AssignedTo = "Water Services Department",
                    EstimatedCost = 1500m,
                    ActualCost = 1800m,
                    CreatedDate = DateTime.Now.AddDays(-10),
                    UpdatedDate = DateTime.Now.AddDays(-2),
                    ResolvedDate = DateTime.Now.AddDays(-2),
                    ResolutionNotes = "Pipe was successfully repaired. Leak has been stopped."
                },
                new ServiceRequest
                {
                    Title = "Street light not working",
                    Description = "The street light at the corner of Elm Street and Pine Avenue has been out for a week. It's very dark at night and poses a security risk.",
                    Type = ServiceType.StreetLight,
                    Location = "Corner of Elm Street and Pine Avenue",
                    Latitude = -26.2031,
                    Longitude = 28.0463,
                    Status = RequestStatus.Submitted,
                    Priority = Priority.Medium,
                    ReporterName = "Mike Wilson",
                    ReporterEmail = "mike.wilson@email.com",
                    ReporterPhone = "+27 84 345 6789",
                    CreatedDate = DateTime.Now.AddDays(-2)
                },
                new ServiceRequest
                {
                    Title = "Traffic signal malfunction",
                    Description = "The traffic signal at the busy intersection of Highway 1 and Central Avenue is not working properly. It's causing traffic congestion and safety concerns.",
                    Type = ServiceType.TrafficSignal,
                    Location = "Highway 1 and Central Avenue intersection",
                    Latitude = -26.2021,
                    Longitude = 28.0453,
                    Status = RequestStatus.UnderReview,
                    Priority = Priority.Critical,
                    ReporterName = "Lisa Brown",
                    ReporterEmail = "lisa.brown@email.com",
                    ReporterPhone = "+27 85 456 7890",
                    AssignedTo = "Traffic Department",
                    EstimatedCost = 5000m,
                    CreatedDate = DateTime.Now.AddDays(-1),
                    UpdatedDate = DateTime.Now.AddHours(-2)
                },
                new ServiceRequest
                {
                    Title = "Missed garbage collection",
                    Description = "The garbage collection was missed on our street this week. Bins are overflowing and creating a health hazard.",
                    Type = ServiceType.GarbageCollection,
                    Location = "456 Oak Street, Residential Area",
                    Latitude = -26.2061,
                    Longitude = 28.0493,
                    Status = RequestStatus.Completed,
                    Priority = Priority.Medium,
                    ReporterName = "David Miller",
                    ReporterEmail = "david.miller@email.com",
                    ReporterPhone = "+27 86 567 8901",
                    AssignedTo = "Waste Management Department",
                    EstimatedCost = 200m,
                    ActualCost = 200m,
                    CreatedDate = DateTime.Now.AddDays(-7),
                    UpdatedDate = DateTime.Now.AddDays(-1),
                    ResolvedDate = DateTime.Now.AddDays(-1),
                    ResolutionNotes = "Additional collection scheduled and completed. All bins emptied."
                }
            };

            context.ServiceRequests.AddRange(serviceRequests);
            await context.SaveChangesAsync();

            // Add some comments to the requests
            var comments = new List<ServiceRequestComment>
            {
                new ServiceRequestComment
                {
                    ServiceRequestId = 1,
                    Comment = "Thank you for reporting this issue. We have assigned it to our road maintenance team.",
                    AuthorName = "Municipal Staff",
                    AuthorEmail = "staff@municipality.gov.za",
                    IsInternal = false,
                    CreatedDate = DateTime.Now.AddDays(-4)
                },
                new ServiceRequestComment
                {
                    ServiceRequestId = 1,
                    Comment = "Work has begun on the pothole repair. Expected completion within 2 days.",
                    AuthorName = "Public Works Team",
                    AuthorEmail = "publicworks@municipality.gov.za",
                    IsInternal = true,
                    CreatedDate = DateTime.Now.AddDays(-2)
                },
                new ServiceRequestComment
                {
                    ServiceRequestId = 2,
                    Comment = "This is a critical issue that needs immediate attention. Emergency team dispatched.",
                    AuthorName = "Water Services",
                    AuthorEmail = "water@municipality.gov.za",
                    IsInternal = true,
                    CreatedDate = DateTime.Now.AddDays(-9)
                },
                new ServiceRequestComment
                {
                    ServiceRequestId = 4,
                    Comment = "Traffic control measures implemented while repairs are being conducted.",
                    AuthorName = "Traffic Department",
                    AuthorEmail = "traffic@municipality.gov.za",
                    IsInternal = true,
                    CreatedDate = DateTime.Now.AddHours(-1)
                }
            };

            context.ServiceRequestComments.AddRange(comments);
            await context.SaveChangesAsync();
        }
    }
}
