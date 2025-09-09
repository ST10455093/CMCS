using Microsoft.AspNetCore.Mvc;
using CMCS.Models;

namespace CMCS.Controllers
{
    public class ClaimsController : Controller
    {
        public IActionResult Index(string status = "all", string search = "")
        {
            var claims = GetMockClaims();

            // Filter by status
            if (!string.IsNullOrEmpty(status) && status != "all")
            {
                if (Enum.TryParse<ClaimStatus>(status, true, out var statusEnum))
                {
                    claims = claims.Where(c => c.Status == statusEnum).ToList();
                }
            }

            // Filter by search term
            if (!string.IsNullOrEmpty(search))
            {
                claims = claims.Where(c =>
                    c.ClaimNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Lecturer.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            ViewBag.StatusFilter = status;
            ViewBag.SearchTerm = search;

            return View(claims);
        }

        public IActionResult Create()
        {
            return View(new Claim { SubmittedDate = DateTime.Now });
        }

        [HttpPost]
        public IActionResult Create(Claim claim, List<IFormFile> documents)
        {
            if (ModelState.IsValid)
            {
                // Generate claim number
                claim.ClaimNumber = $"CLAIM-{DateTime.Now:yyyyMM}-{new Random().Next(1000, 9999)}";
                claim.Status = ClaimStatus.Pending;
                claim.SubmittedDate = DateTime.Now;

                // In real app, save to database
                // _context.Claims.Add(claim);
                // await _context.SaveChangesAsync();

                // Handle file uploads
                if (documents != null && documents.Count > 0)
                {
                    foreach (var file in documents)
                    {
                        if (file.Length > 0)
                        {
                            // In real app, save file and create SupportingDocument record
                            var document = new SupportingDocument
                            {
                                FileName = file.FileName,
                                ContentType = file.ContentType,
                                FileSize = file.Length,
                                UploadedDate = DateTime.Now
                            };
                        }
                    }
                }

                TempData["Success"] = "Claim submitted successfully!";
                return RedirectToAction("Index");
            }

            return View(claim);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            // In real app, update claim status in database
            TempData["Success"] = "Claim approved successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reject(int id, string comments)
        {
            // In real app, update claim status and add comments
            TempData["Success"] = "Claim rejected.";
            return RedirectToAction("Index");
        }

        private List<Claim> GetMockClaims()
        {
            return new List<Claim>
            {
                new Claim
                {
                    Id = 1,
                    ClaimNumber = "CLAIM-001",
                    Lecturer = new User { FirstName = "Sarah", LastName = "Johnson" },
                    Period = "November 2024",
                    Hours = 32,
                    HourlyRate = 450,
                    Status = ClaimStatus.Pending,
                    SubmittedDate = DateTime.Now.AddDays(-1),
                    Description = "Software Engineering lectures and practical sessions"
                },
                new Claim
                {
                    Id = 2,
                    ClaimNumber = "CLAIM-002",
                    Lecturer = new User { FirstName = "Michael", LastName = "Chen" },
                    Period = "November 2024",
                    Hours = 28,
                    HourlyRate = 500,
                    Status = ClaimStatus.Approved,
                    SubmittedDate = DateTime.Now.AddDays(-2),
                    Description = "Database Management System lectures"
                },
                new Claim
                {
                    Id = 3,
                    ClaimNumber = "CLAIM-003",
                    Lecturer = new User { FirstName = "Emily", LastName = "Davis" },
                    Period = "November 2024",
                    Hours = 40,
                    HourlyRate = 425,
                    Status = ClaimStatus.UnderReview,
                    SubmittedDate = DateTime.Now.AddDays(-1),
                    Description = "Computer Networks and practical labs"
                }
            };
        }
    }
}