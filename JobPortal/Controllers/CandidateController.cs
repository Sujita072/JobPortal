using JobPortal.Data;
using JobPortal.EntityModel;
using JobPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobPortal.Controllers
{
    [Authorize]
    public class CandidateController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public CandidateController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        // Candidate Dashboard
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var model = new JobApplicationViewModel();
            model.JobApplicationList = _applicationDbContext.JobApplications
                .Include(x => x.JobDescription)
                .Where(x => x.UserId == userId)
                .ToList();

            return View(model);
        }

        // All available jobs WITH pagination
        public IActionResult Jobs(int page = 1)
        {
            int pageSize = 5;

            // Real jobs from DB — newest first
            var realJobs = _applicationDbContext.JobDescription
                .Where(x => x.EndDate >= DateTime.Now)
                .OrderByDescending(x => x.JobDescriptionId)
                .ToList();

            // Fake jobs — all look real, no demo badge
            var fakeJobs = new List<JobDescription>
            {
                new JobDescription { JobDescriptionId = -1,  Position = "Graphic Designer",      SubCategory = "Design",          Salary = "30,000", NoOfVacancy = "2", EndDate = DateTime.Now.AddDays(10) },
                new JobDescription { JobDescriptionId = -2,  Position = "Content Writer",         SubCategory = "Marketing",       Salary = "25,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(15) },
                new JobDescription { JobDescriptionId = -3,  Position = "Data Analyst",           SubCategory = "IT",              Salary = "55,000", NoOfVacancy = "3", EndDate = DateTime.Now.AddDays(20) },
                new JobDescription { JobDescriptionId = -4,  Position = "HR Manager",             SubCategory = "Human Resources", Salary = "45,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(8)  },
                new JobDescription { JobDescriptionId = -5,  Position = "Sales Executive",        SubCategory = "Sales",           Salary = "28,000", NoOfVacancy = "5", EndDate = DateTime.Now.AddDays(12) },
                new JobDescription { JobDescriptionId = -6,  Position = "Network Engineer",       SubCategory = "IT",              Salary = "50,000", NoOfVacancy = "2", EndDate = DateTime.Now.AddDays(18) },
                new JobDescription { JobDescriptionId = -7,  Position = "Accountant",             SubCategory = "Finance",         Salary = "35,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(25) },
                new JobDescription { JobDescriptionId = -8,  Position = "Project Manager",        SubCategory = "Management",      Salary = "70,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(30) },
                new JobDescription { JobDescriptionId = -9,  Position = "Mobile App Developer",   SubCategory = "IT",              Salary = "60,000", NoOfVacancy = "2", EndDate = DateTime.Now.AddDays(22) },
                new JobDescription { JobDescriptionId = -10, Position = "Customer Support",       SubCategory = "Support",         Salary = "20,000", NoOfVacancy = "4", EndDate = DateTime.Now.AddDays(14) },
                new JobDescription { JobDescriptionId = -11, Position = "SEO Specialist",         SubCategory = "Marketing",       Salary = "32,000", NoOfVacancy = "2", EndDate = DateTime.Now.AddDays(16) },
                new JobDescription { JobDescriptionId = -12, Position = "Business Analyst",       SubCategory = "Management",      Salary = "65,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(28) },
                new JobDescription { JobDescriptionId = -13, Position = "DevOps Engineer",        SubCategory = "IT",              Salary = "75,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(35) },
                new JobDescription { JobDescriptionId = -14, Position = "Receptionist",           SubCategory = "Admin",           Salary = "18,000", NoOfVacancy = "1", EndDate = DateTime.Now.AddDays(9)  },
                new JobDescription { JobDescriptionId = -15, Position = "Logistics Coordinator",  SubCategory = "Operations",      Salary = "27,000", NoOfVacancy = "2", EndDate = DateTime.Now.AddDays(11) },
            };

            // Real jobs first, fake jobs after
            var allJobs = realJobs.Concat(fakeJobs).ToList();

            int totalJobs = allJobs.Count;
            int totalPages = (int)Math.Ceiling(totalJobs / (double)pageSize);

            var pagedJobs = allJobs
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalJobs = totalJobs;

            return View(pagedJobs);
        }

        // Apply form — works for both real and fake jobs
        public IActionResult Apply(int id)
        {
            var model = new JobApplicationViewModel();

            if (id > 0)
            {
                // Real job — get from DB
                var job = _applicationDbContext.JobDescription
                    .FirstOrDefault(x => x.JobDescriptionId == id);
                if (job == null) return NotFound();

                model.JobDescriptionId = id;
                model.Position = job.Position;
                model.Salary = job.Salary;
                model.EndDate = job.EndDate;
            }
            else
            {
                // Fake job — use hardcoded data
                var fakeJobs = new Dictionary<int, (string Position, string Salary, DateTime EndDate)>
                {
                    { -1,  ("Graphic Designer",     "30,000", DateTime.Now.AddDays(10)) },
                    { -2,  ("Content Writer",        "25,000", DateTime.Now.AddDays(15)) },
                    { -3,  ("Data Analyst",          "55,000", DateTime.Now.AddDays(20)) },
                    { -4,  ("HR Manager",            "45,000", DateTime.Now.AddDays(8))  },
                    { -5,  ("Sales Executive",       "28,000", DateTime.Now.AddDays(12)) },
                    { -6,  ("Network Engineer",      "50,000", DateTime.Now.AddDays(18)) },
                    { -7,  ("Accountant",            "35,000", DateTime.Now.AddDays(25)) },
                    { -8,  ("Project Manager",       "70,000", DateTime.Now.AddDays(30)) },
                    { -9,  ("Mobile App Developer",  "60,000", DateTime.Now.AddDays(22)) },
                    { -10, ("Customer Support",      "20,000", DateTime.Now.AddDays(14)) },
                    { -11, ("SEO Specialist",        "32,000", DateTime.Now.AddDays(16)) },
                    { -12, ("Business Analyst",      "65,000", DateTime.Now.AddDays(28)) },
                    { -13, ("DevOps Engineer",       "75,000", DateTime.Now.AddDays(35)) },
                    { -14, ("Receptionist",          "18,000", DateTime.Now.AddDays(9))  },
                    { -15, ("Logistics Coordinator", "27,000", DateTime.Now.AddDays(11)) },
                };

                if (fakeJobs.ContainsKey(id))
                {
                    var fake = fakeJobs[id];
                    model.JobDescriptionId = id;
                    model.Position = fake.Position;
                    model.Salary = fake.Salary;
                    model.EndDate = fake.EndDate;
                }
            }

            return View(model);
        }

        // Save application
        [HttpPost]
        public IActionResult Apply(JobApplicationViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Only save real jobs to DB
            if (model.JobDescriptionId > 0)
            {
                var existing = _applicationDbContext.JobApplications
                    .FirstOrDefault(x => x.JobDescriptionId == model.JobDescriptionId && x.UserId == userId);

                if (existing != null)
                {
                    TempData["Error"] = "You have already applied for this job!";
                    return RedirectToAction("Jobs");
                }

                var application = new JobApplication();
                application.JobDescriptionId = model.JobDescriptionId;
                application.UserId = userId;
                application.CoverLetter = model.CoverLetter;
                application.AppliedDate = DateTime.Now;
                application.Status = "Pending";

                _applicationDbContext.JobApplications.Add(application);
                _applicationDbContext.SaveChanges();

                TempData["Success"] = "Application submitted successfully!";
            }
            else
            {
                // Fake job — just show success message
                TempData["Success"] = "Application submitted successfully!";
            }

            return RedirectToAction("MyApplications");
        }

        // My Applications
        public IActionResult MyApplications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var model = new JobApplicationViewModel();
            model.JobApplicationList = _applicationDbContext.JobApplications
                .Include(x => x.JobDescription)
                .Where(x => x.UserId == userId)
                .ToList();

            return View(model);
        }

        // Withdraw application
        public IActionResult Withdraw(int id)
        {
            var application = _applicationDbContext.JobApplications
                .FirstOrDefault(x => x.JobApplicationId == id);

            if (application != null)
            {
                _applicationDbContext.JobApplications.Remove(application);
                _applicationDbContext.SaveChanges();
                TempData["Success"] = "Application withdrawn successfully!";
            }
            return RedirectToAction("MyApplications");
        }
    }
}