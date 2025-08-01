using InternManagementSystem.Data;
using InternManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternManagementSystem.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }
        //view attendance report
        [HttpGet]
        public async Task<IActionResult> Mark()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStr, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.UserId == userId);

            if (intern == null) return NotFound();

            return View(new List<Intern> { intern }); // view intern in list
        }
// save attend by session
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mark(DateTime AttendanceDate)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStr, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns.FirstOrDefaultAsync(i => i.UserId == userId);
            if (intern == null)
                return NotFound();

            bool alreadyMarked = await _context.AttendanceRecords
                .AnyAsync(a => a.InternId == intern.Id && a.Date.Date == AttendanceDate.Date);

            if (alreadyMarked)
            {
                TempData["Message"] = "✅ Attendance for today has already been registered.";
                return RedirectToAction("Dashboard", "Interns");
            }

            var attendance = new AttendanceRecord
            {
                InternId = intern.Id,
                Date = AttendanceDate,
                IsPresent = true
            };

            _context.AttendanceRecords.Add(attendance);
            await _context.SaveChangesAsync();

            TempData["Message"] = "📅 Your attendance has been successfully registered.";
            return RedirectToAction("Dashboard", "Interns");
        }

        //view all attendence
        public async Task<IActionResult> Records()
        {
            var records = await _context.AttendanceRecords
                .Include(a => a.Intern)
                .ThenInclude(i => i.User)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return View(records);
        }
    }
}