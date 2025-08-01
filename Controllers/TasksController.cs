using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InternManagementSystem.Controllers
{
    public class TasksController : Controller
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Submit(Guid id)
        {
            var model = new SubmitTaskViewModel { TaskId = id };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(SubmitTaskViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStr, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns.FirstOrDefaultAsync(i => i.UserId == userId);
            if (intern == null)
                return NotFound();

            var submission = new TaskSubmission
            {
                InternId = intern.Id,
                TaskId = model.TaskId,
                SubmissionUrl = model.SubmissionUrl,
                SubmittedAt = DateTime.Now
            };

            _context.TaskSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Submission saved successfully!";
            return RedirectToAction("Dashboard", "Interns");
        }

        public async Task<IActionResult> SubmittedList()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStr, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns
                .Include(i => i.TaskSubmissions)
                    .ThenInclude(ts => ts.Task)
                .FirstOrDefaultAsync(i => i.UserId == userId);

            var submissions = intern?.TaskSubmissions
                .OrderByDescending(ts => ts.SubmittedAt)
                .ToList() ?? new();

            return View(submissions);
        }

        [HttpGet]
        public async Task<IActionResult> Comment()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStr, out Guid userId))
                return RedirectToAction("Index", "Login");

            var intern = await _context.Interns
                .Include(i => i.Tasks)
                .FirstOrDefaultAsync(i => i.UserId == userId);

            if (intern == null)
                return NotFound();

            var model = new CommentViewModel();
            ViewBag.AvailableTasks = intern.Tasks
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Title })
                .ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comment(CommentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (Guid.TryParse(userIdStr, out Guid userId))
                {
                    var intern = await _context.Interns
                        .Include(i => i.Tasks)
                        .FirstOrDefaultAsync(i => i.UserId == userId);

                    ViewBag.AvailableTasks = intern?.Tasks
                        .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Title })
                        .ToList();
                }

                return View(model);
            }

            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == model.TaskId);
            if (!taskExists)
            {
                TempData["ErrorMessage"] = "⚠️ Selected task does not exist.";
                return RedirectToAction("Comment");
            }

            var userIdStrPost = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdStrPost, out Guid userIdPost))
                return RedirectToAction("Index", "Login");

            var internPost = await _context.Interns.FirstOrDefaultAsync(i => i.UserId == userIdPost);
            if (internPost == null)
                return NotFound();

            var comment = new TaskComment
            {
                InternId = internPost.Id,
                TaskId = model.TaskId,
                Content = model.Content,
                CreatedAt = DateTime.Now
            };

            _context.TaskComments.Add(comment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Comment submitted successfully!";
            return RedirectToAction("Dashboard", "Interns");
        }
    }
}