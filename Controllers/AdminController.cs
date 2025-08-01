using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace InternManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalSupervisors = _context.Supervisors.Count();
            ViewBag.TotalInterns = _context.Interns.Count();
            ViewBag.TotalTasks = _context.AdminTasks.Count();
            ViewBag.TotalMeetings = _context.Meetings.Count();
            return View();
        }
        public IActionResult CreateSupervisor()
        {
            return View();
        }

        // ➕  create new intern
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSupervisor(CreateSupervisorViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (emailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "⚠️ Email already exists.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Email,
                Email = model.Email,
                PasswordHash = model.Password,
                Role = UserRole.Supervisor
            };

            var supervisor = new Supervisor
            {
                Id = Guid.NewGuid(),
                FullName = model.FullName,
                Department = model.Department,
                ExperienceYears = model.ExperienceYears,
                User = user
            };

            _context.Supervisors.Add(supervisor);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Supervisor created successfully!";
            return RedirectToAction("ManageSupervisors");
        }

        [HttpGet]
        public IActionResult AddSupervisor() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSupervisor(Supervisor supervisor)
        {
            if (ModelState.IsValid)
            {
                supervisor.Id = Guid.NewGuid();
                supervisor.IsActive = true;
                _context.Supervisors.Add(supervisor);
                _context.SaveChanges();
                return RedirectToAction("ManageSupervisors");
            }
            return View(supervisor);
        }

        [HttpGet]
        public IActionResult ManageSupervisors()
        {
            var supervisors = _context.Supervisors.ToList();
            return View(supervisors);
        }

        public IActionResult DeleteSupervisor(Guid id)
        {
            var supervisor = _context.Supervisors.FirstOrDefault(s => s.Id == id);
            if (supervisor == null) return NotFound();

            _context.Supervisors.Remove(supervisor);
            _context.SaveChanges();

            return RedirectToAction("ManageSupervisors");
        }

        [HttpGet]
        public IActionResult ManageInterns()
        {
            var interns = _context.Interns
                .Select(i => new Intern
                {
                    Id = i.Id,
                    FullName = i.FullName,
                    Major = i.Major,
                    JoinDate = i.JoinDate,
                    IsActive = i.IsActive
                }).ToList();

            return View(interns);
        }

        public IActionResult DeleteIntern(Guid id)
        {
            var intern = _context.Interns.FirstOrDefault(i => i.Id == id);
            if (intern == null) return NotFound();

            _context.Interns.Remove(intern);
            _context.SaveChanges();

            return RedirectToAction("ManageInterns");
        }

        public IActionResult ToggleInternStatus(Guid id)
        {
            var intern = _context.Interns.FirstOrDefault(i => i.Id == id);
            if (intern == null) return NotFound();

            intern.IsActive = !intern.IsActive;
            _context.SaveChanges();

            return RedirectToAction("ManageInterns");
        }

        [HttpGet]
        public IActionResult EditIntern(Guid id)
        {
            var intern = _context.Interns.FirstOrDefault(i => i.Id == id);
            if (intern == null) return NotFound();

            return View(intern);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditIntern(Intern intern)
        {
            if (!ModelState.IsValid)
                return View(intern);

            var existing = _context.Interns.FirstOrDefault(i => i.Id == intern.Id);
            if (existing == null) return NotFound();

            existing.FullName = intern.FullName;
            existing.Major = intern.Major;
            existing.JoinDate = intern.JoinDate;
            existing.IsActive = intern.IsActive;

            _context.SaveChanges();
            return RedirectToAction("ManageInterns");
        }

        [HttpGet]
        public IActionResult AllAssignedTasks()
        {
            var tasks = _context.AdminTasks
                .Include(t => t.Supervisor)
                .OrderByDescending(t => t.AssignedAt)
                .ToList();

            return View(tasks);
        }

        [HttpGet]
        public IActionResult All()
        {
            var tasks = _context.AdminTasks
                .Include(t => t.Supervisor)
                .OrderByDescending(t => t.AssignedAt)
                .ToList();

            return View("AllAssignedTasks", tasks);
        }

        [HttpGet]
        public IActionResult Assign()
        {
            var model = new AdminTaskViewModel
            {
                Supervisors = _context.Supervisors.ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Assign(AdminTaskViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Supervisors = _context.Supervisors.ToList();
                return View(model);
            }

            var task = new AdminTask
            {
                Id = Guid.NewGuid(),
                Title = model.Title,
                Description = model.Description,
                SupervisorId = model.SupervisorId,
                AssignedAt = DateTime.Now
            };

            _context.AdminTasks.Add(task);
            _context.SaveChanges();

            return RedirectToAction("AllAssignedTasks");
        }

        [HttpGet]
        public IActionResult SavedReports()
        {
            var reports = _context.SavedReports
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();

            return View(reports);
        }

        [HttpGet]
        public IActionResult CreateMeeting()
        {
            ViewBag.Supervisors = new SelectList(_context.Supervisors.ToList(), "Id", "FullName");
            return View(new Meeting());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateMeeting([Bind("Title,Description,ScheduledAt,Location,SupervisorId")] Meeting meeting)
        {
            if (ModelState.IsValid)
            {
                meeting.Id = Guid.NewGuid();
                _context.Meetings.Add(meeting);
                _context.SaveChanges();
                return RedirectToAction("AllMeetings");
            }

            ViewBag.Supervisors = new SelectList(_context.Supervisors.ToList(), "Id", "FullName");
            return View(meeting);
        }

        public IActionResult AllMeetings()
        {
            var meetings = _context.Meetings
                .OrderByDescending(m => m.ScheduledAt)
                .ToList();

            return View(meetings);
        }

        [HttpPost]
        public async Task<IActionResult> EditMeeting(int id, Meeting updatedMeeting)
        {
            var meeting = await _context.Meetings.FindAsync(id);
            if (meeting == null) return NotFound();

            meeting.Title = updatedMeeting.Title;
         
            await _context.SaveChangesAsync();
            return RedirectToAction("AllMeetings");
        }

        public IActionResult DeleteMeeting(Guid id)
        {
            var meeting = _context.Meetings.FirstOrDefault(m => m.Id == id);
            if (meeting != null)
            {
                _context.Meetings.Remove(meeting);
                _context.SaveChanges();
            }
            return RedirectToAction("AllMeetings");
        }

        [HttpGet]
        public IActionResult ExportInternsToExcel()
        {
            var interns = _context.Interns.ToList();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Interns");

                worksheet.Cells[1, 1].Value = "Full Name";
                worksheet.Cells[1, 2].Value = "Major";
                worksheet.Cells[1, 3].Value = "Join Date";
                worksheet.Cells[1, 4].Value = "Status";

                int row = 2;
                foreach (var intern in interns)
                {
                    worksheet.Cells[row, 1].Value = intern.FullName;
                    worksheet.Cells[row, 2].Value = intern.Major;
                    worksheet.Cells[row, 3].Value = intern.JoinDate.ToShortDateString();
                    worksheet.Cells[row, 4].Value = intern.IsActive ? "Active" : "Inactive";
                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                var fileName = "Interns_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";

                var report = new SavedReport
                {
                    Id = Guid.NewGuid(),
                    ReportName = "Interns Report",
                    FileType = "Excel",
                    FileName = fileName,
                    GeneratedAt = DateTime.Now
                };

                _context.SavedReports.Add(report);
                _context.SaveChanges();

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Interns_Report.xlsx");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewAllMeetings()
        {
            var meetings = await _context.Meetings
                .Include(m => m.Supervisor)
                .OrderByDescending(m => m.ScheduledAt)
                .ToListAsync();

            return View(meetings);
        }
    }
}
