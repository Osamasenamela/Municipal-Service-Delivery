using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Municipal_Service_Delivery.Data;
using Municipal_Service_Delivery.Models;

namespace Municipal_Service_Delivery.Controllers
{
    public class ServiceRequestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ServiceRequestController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: ServiceRequest
        public async Task<IActionResult> Index(string? status, string? type, string? search)
        {
            var query = _context.ServiceRequests
                .Include(sr => sr.Images)
                .Include(sr => sr.Comments)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<RequestStatus>(status, out var statusEnum))
            {
                query = query.Where(sr => sr.Status == statusEnum);
            }

            if (!string.IsNullOrEmpty(type) && Enum.TryParse<ServiceType>(type, out var typeEnum))
            {
                query = query.Where(sr => sr.Type == typeEnum);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(sr => sr.Title.Contains(search) || 
                                        sr.Description.Contains(search) || 
                                        sr.Location.Contains(search));
            }

            var serviceRequests = await query
                .OrderByDescending(sr => sr.CreatedDate)
                .ToListAsync();

            ViewBag.StatusFilter = status;
            ViewBag.TypeFilter = type;
            ViewBag.SearchTerm = search;

            return View(serviceRequests);
        }

        // GET: ServiceRequest/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests
                .Include(sr => sr.Images)
                .Include(sr => sr.Comments.OrderBy(c => c.CreatedDate))
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // GET: ServiceRequest/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ServiceRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,Type,Location,Latitude,Longitude,Priority,ReporterName,ReporterEmail,ReporterPhone")] ServiceRequest serviceRequest, IFormFileCollection? images)
        {
            if (ModelState.IsValid)
            {
                serviceRequest.CreatedDate = DateTime.Now;
                serviceRequest.Status = RequestStatus.Submitted;

                _context.Add(serviceRequest);
                await _context.SaveChangesAsync();

                // Handle image uploads
                if (images != null && images.Count > 0)
                {
                    await UploadImages(serviceRequest.Id, images);
                }

                TempData["SuccessMessage"] = "Service request submitted successfully!";
                return RedirectToAction(nameof(Details), new { id = serviceRequest.Id });
            }

            return View(serviceRequest);
        }

        // GET: ServiceRequest/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests.FindAsync(id);
            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // POST: ServiceRequest/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Type,Location,Latitude,Longitude,Status,Priority,ReporterName,ReporterEmail,ReporterPhone,AssignedTo,ResolutionNotes,EstimatedCost,ActualCost")] ServiceRequest serviceRequest)
        {
            if (id != serviceRequest.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    serviceRequest.UpdatedDate = DateTime.Now;
                    if (serviceRequest.Status == RequestStatus.Completed && !serviceRequest.ResolvedDate.HasValue)
                    {
                        serviceRequest.ResolvedDate = DateTime.Now;
                    }

                    _context.Update(serviceRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceRequestExists(serviceRequest.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["SuccessMessage"] = "Service request updated successfully!";
                return RedirectToAction(nameof(Details), new { id = serviceRequest.Id });
            }

            return View(serviceRequest);
        }

        // GET: ServiceRequest/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests
                .Include(sr => sr.Images)
                .Include(sr => sr.Comments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // POST: ServiceRequest/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);
            if (serviceRequest != null)
            {
                _context.ServiceRequests.Remove(serviceRequest);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Service request deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: ServiceRequest/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int serviceRequestId, string comment, string authorName, string? authorEmail, bool isInternal = false)
        {
            if (string.IsNullOrWhiteSpace(comment))
            {
                TempData["ErrorMessage"] = "Comment cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = serviceRequestId });
            }

            var serviceRequestComment = new ServiceRequestComment
            {
                ServiceRequestId = serviceRequestId,
                Comment = comment,
                AuthorName = authorName,
                AuthorEmail = authorEmail,
                IsInternal = isInternal,
                CreatedDate = DateTime.Now
            };

            _context.ServiceRequestComments.Add(serviceRequestComment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Comment added successfully!";
            return RedirectToAction(nameof(Details), new { id = serviceRequestId });
        }

        private bool ServiceRequestExists(int id)
        {
            return _context.ServiceRequests.Any(e => e.Id == id);
        }

        private async Task UploadImages(int serviceRequestId, IFormFileCollection images)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "service-requests");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            foreach (var image in images)
            {
                if (image.Length > 0)
                {
                    var fileName = $"{serviceRequestId}_{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    var serviceRequestImage = new ServiceRequestImage
                    {
                        ServiceRequestId = serviceRequestId,
                        FileName = fileName,
                        FilePath = $"/uploads/service-requests/{fileName}",
                        FileSize = image.Length,
                        ContentType = image.ContentType,
                        UploadedDate = DateTime.Now
                    };

                    _context.ServiceRequestImages.Add(serviceRequestImage);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
