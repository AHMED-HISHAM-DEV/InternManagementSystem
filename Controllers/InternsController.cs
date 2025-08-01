using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternManagementSystem.Controllers
{
    public class InternsController : Controller
    {
        private readonly AppDbContext _context;

        public InternsController(AppDbContext context)
        {
            _context = context;
        }

        //  Dashboard 
        public async Task<IActionResult> Dashboard()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns
                .Include(i => i.Tasks)
                .Include(i => i.TaskSubmissions)
                .FirstOrDefaultAsync(i => i.UserId == userId);

            var submittedTaskIds = intern?.TaskSubmissions
                .Select(ts => ts.TaskId)
                .ToHashSet();

            var unsubmittedTasks = intern?.Tasks
                .Where(t => submittedTaskIds == null || !submittedTaskIds.Contains(t.Id))
                .ToList() ?? new();

            ViewBag.UnsubmittedTasks = unsubmittedTasks;
            ViewBag.SubmittedTasks = intern?.TaskSubmissions ?? new List<TaskSubmission>();

            return View(intern);
        }

        //  عرض جميع المتدربين
        public async Task<IActionResult> Index()
        {
            var interns = await _context.Interns
                .Include(i => i.User)
                .OrderBy(i => i.FullName)
                .ToListAsync();

            return View(interns);
        }

        //  عرض تفاصيل متدرب واحد
        public async Task<IActionResult> Details(Guid id)
        {
            var intern = await _context.Interns
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            return intern == null ? NotFound() : View(intern);
        }

        //   create intern
        public IActionResult Create() => View();

        // ➕  create new intern
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInternViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (emailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "⚠️ The email is already in use.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Email,
                Email = model.Email,
                PasswordHash = model.Password,
                Role = UserRole.Intern
            };

            var intern = new Intern
            {
                FullName = model.FullName,
                Major = model.Major,
                IsActive = model.IsActive,
                JoinDate = DateTime.Now,
                User = user
            };

            _context.Interns.Add(intern);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Create Intern Success.";
            return RedirectToAction(nameof(Index));
        }

        // ✏️ view form update data from intern
        public async Task<IActionResult> Edit(Guid id)
        {
            var intern = await _context.Interns
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (intern == null)
                return NotFound();

            var model = new EditInternViewModel
            {
                Id = intern.Id,
                FullName = intern.FullName,
                Major = intern.Major,
                IsActive = intern.IsActive,
                Email = intern.User.Email
            };

            return View(model);
        }

        // ✏️execute update data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditInternViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var intern = await _context.Interns
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == model.Id);

            if (intern == null)
                return NotFound();

            intern.FullName = model.FullName;
            intern.Major = model.Major;
            intern.IsActive = model.IsActive;
            intern.User.Email = model.Email;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✏️ Done Edit Data From Intern.";
            return RedirectToAction(nameof(Index));
        }

        // 🗑️ view page for delete intern
        public async Task<IActionResult> Delete(Guid id)
        {
            var intern = await _context.Interns
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            return intern == null ? NotFound() : View(intern);
        }

        // 🗑️ delete intern
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var intern = await _context.Interns
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (intern != null)
            {
                _context.Users.Remove(intern.User);
                _context.Interns.Remove(intern);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "🗑️ Delete Intern Done.";
            }

            return RedirectToAction(nameof(Index));
        }

        // view comment intern
        public async Task<IActionResult> MyComments()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStr, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns
                .Include(i => i.TaskComments)
                .ThenInclude(c => c.Task)
                .FirstOrDefaultAsync(i => i.UserId == userId);

            var comments = intern?.TaskComments
                .OrderByDescending(c => c.CreatedAt)
                .ToList() ?? new();

            return View(comments);
        }
    }
}