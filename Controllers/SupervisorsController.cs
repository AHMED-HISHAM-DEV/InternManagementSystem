using ClosedXML.Excel;
using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Security.Claims;

[Authorize(Roles = "Supervisor")]
public class SupervisorsController : Controller
{
    private readonly AppDbContext _context;

    public SupervisorsController(AppDbContext context)
    {
        _context = context;
    }
	public IActionResult Index()
	{
		var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
		if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
			return RedirectToAction("Index", "Login");

		var supervisor = _context.Supervisors
			.Include(s => s.User)
			.FirstOrDefault(s => s.UserId == userId);

		return View(supervisor); 
	}


	//public IActionResult Index() => View();

	[HttpGet]
    public async Task<IActionResult> AssignTask()
    {
        var model = new AssignTaskViewModel
        {
            Interns = await _context.Interns.Include(i => i.User).ToListAsync()
        };
        return View(model);
    }
    public IActionResult Create() => View();
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignTask(AssignTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Interns = await _context.Interns.Include(i => i.User).ToListAsync();
            return View(model);
        }

        var task = new TaskModel
        {
            Id = Guid.NewGuid(),
            Title = model.TaskTitle
        };

        await _context.Tasks.AddAsync(task);

        var interns = await _context.Interns
            .Include(i => i.Tasks)
            .Where(i => model.InternIds.Contains(i.Id))
            .ToListAsync();

        foreach (var intern in interns)
        {
            if (!intern.Tasks.Contains(task))
            {
                intern.Tasks.Add(task);
            }
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "✅ Task created and assigned to selected interns.";
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> MyAssignedAdminTasks()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var supervisor = await _context.Supervisors
            .FirstOrDefaultAsync(s => s.UserId.ToString() == userId);

        if (supervisor == null)
            return NotFound("Supervisor not found");

        var tasks = await _context.AdminTasks
            .Where(t => t.SupervisorId == supervisor.Id)
            .OrderByDescending(t => t.AssignedAt)
            .ToListAsync();

        return View(tasks);
    }
    public async Task<IActionResult> AssignedTasks(string? search)
    {
        var internsQuery = _context.Interns
            .Include(i => i.User)
            .Include(i => i.Tasks)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            internsQuery = internsQuery.Where(i => i.FullName.Contains(search));
        }

        var interns = await internsQuery.ToListAsync();
        ViewBag.Search = search;
        return View(interns);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnassignTask(Guid internId, Guid taskId)
    {
        var intern = await _context.Interns
            .Include(i => i.Tasks)
            .FirstOrDefaultAsync(i => i.Id == internId);

        var task = await _context.Tasks.FindAsync(taskId);

        if (intern != null && task != null && intern.Tasks.Contains(task))
        {
            intern.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"🗑️ '{task.Title}' unassigned from {intern.FullName}.";
        }
        else
        {
            TempData["ErrorMessage"] = "⚠️ Failed to unassign task.";
        }

        return RedirectToAction("AssignedTasks");
    }

    public async Task<IActionResult> Comments()
    {
        var comments = await _context.TaskComments
            .Include(c => c.Intern)
            .Include(c => c.Task)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(Guid commentId, string response)
    {
        var comment = await _context.TaskComments.FindAsync(commentId);
        if (comment == null) return NotFound();

        comment.SupervisorResponse = response;
        comment.RespondedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "✅ Response saved.";
        return RedirectToAction("Comments");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RateSubmission(Guid submissionId, int Rating, string? EvaluationComment)
    {
        var submission = await _context.TaskSubmissions.FindAsync(submissionId);
        if (submission == null)
        {
            TempData["ErrorMessage"] = "⚠️ Submission not found.";
            return RedirectToAction("SubmissionsOverview");
        }

        submission.Rating = Rating;
        submission.EvaluationComment = EvaluationComment;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "⭐ تم حفظ التقييم بنجاح";
        return RedirectToAction("SubmissionsOverview");
    }

    public async Task<IActionResult> SubmissionsOverview()
    {
        var submissions = await _context.TaskSubmissions
            .Include(s => s.Intern)
            .Include(s => s.Task)
            .ToListAsync();

        return View(submissions);
    }

    public async Task<IActionResult> RecordsAttendance(string? name, DateTime? date, int? absenceCount, string? comparison)
    {
        var internsQuery = _context.Interns
            .Include(i => i.AttendanceNotes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            internsQuery = internsQuery.Where(i => i.FullName.Contains(name));
        }

        if (date.HasValue)
        {
            internsQuery = internsQuery.Where(i => i.AttendanceNotes.Any(n => n.SubmittedAt.Date == date.Value.Date));
        }

        if (absenceCount.HasValue && !string.IsNullOrEmpty(comparison))
        {
            internsQuery = comparison switch
            {
                "lt" => internsQuery.Where(i => i.AttendanceNotes.Count < absenceCount),
                "gt" => internsQuery.Where(i => i.AttendanceNotes.Count > absenceCount),
                "eq" => internsQuery.Where(i => i.AttendanceNotes.Count == absenceCount),
                _ => internsQuery
            };
        }

        var interns = await internsQuery.ToListAsync();
        return View(interns);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExportAttendanceToExcel()
    {
        var interns = await _context.Interns.Include(i => i.AttendanceNotes).ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Attendance Records");

        worksheet.Cell(1, 1).Value = "Full Name";
        worksheet.Cell(1, 2).Value = "Major";
        worksheet.Cell(1, 3).Value = "Absence Count";
        worksheet.Cell(1, 4).Value = "Last Note";
        worksheet.Cell(1, 5).Value = "Last SubmittedAt";

        int row = 2;
        foreach (var intern in interns)
        {
            var lastNote = intern.AttendanceNotes.OrderByDescending(n => n.SubmittedAt).FirstOrDefault();

            worksheet.Cell(row, 1).Value = intern.FullName;
            worksheet.Cell(row, 2).Value = intern.Major;
            worksheet.Cell(row, 3).Value = intern.AttendanceNotes.Count;
            worksheet.Cell(row, 4).Value = lastNote?.Note ?? "No notes";
            worksheet.Cell(row, 5).Value = lastNote?.SubmittedAt.ToString("g") ?? "-";
            row++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        var report = new AttendanceReport
        {
            Id = Guid.NewGuid(),
            GeneratedAt = DateTime.Now,
            ReportData = stream.ToArray(),
            FileName = $"AttendanceReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        _context.AttendanceReports.Add(report);
        await _context.SaveChangesAsync();

        return File(report.ReportData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", report.FileName);
    }

    public async Task<IActionResult> SavedReports()
    {
        var reports = await _context.AttendanceReports
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();

        return View(reports);
    }

    public async Task<IActionResult> DownloadReport(Guid id)
    {
        var report = await _context.AttendanceReports.FindAsync(id);
        if (report == null) return NotFound();

        return File(report.ReportData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", report.FileName);
    }

    [HttpGet]
    public async Task<IActionResult> AutoMarkAbsence()
    {
        var today = DateTime.Today;
        var interns = await _context.Interns.ToListAsync();

        foreach (var intern in interns)
        {
            bool alreadyMarked = await _context.AttendanceRecords
                .AnyAsync(a => a.InternId == intern.Id && a.Date == today);

            if (!alreadyMarked)
            {
                _context.AttendanceRecords.Add(new AttendanceRecord
                {
                    Id = Guid.NewGuid(),
                    InternId = intern.Id,
                    Date = today,
                    IsPresent = false
                });
            }
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "✅ Absences were automatically recorded for those absent today.";
        return RedirectToAction("RecordsAttendance");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExportFullAttendanceReport()
    {
        var interns = await _context.Interns.Include(i => i.AttendanceRecords).ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Full Attendance");

        worksheet.Cell(1, 1).Value = "Full Name";
        worksheet.Cell(1, 2).Value = "Major";
        worksheet.Cell(1, 3).Value = "Date";
        worksheet.Cell(1, 4).Value = "Is Present";

        int row = 2;
        foreach (var intern in interns)
        {
            foreach (var record in intern.AttendanceRecords.OrderByDescending(r => r.Date))
            {
                worksheet.Cell(row, 1).Value = intern.FullName;
                worksheet.Cell(row, 2).Value = intern.Major;
                worksheet.Cell(row, 3).Value = record.Date.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 4).Value = record.IsPresent ? "Present" : "Absent";
                row++;
            }
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        var report = new AttendanceReport
        {
            Id = Guid.NewGuid(),
            GeneratedAt = DateTime.Now,
            ReportData = stream.ToArray(),
            FileName = $"FullAttendanceReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        _context.AttendanceReports.Add(report);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "✅ Full attendance report saved successfully!";
        return RedirectToAction("SavedReports");
    }

    public async Task<IActionResult> MyMeetings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var supervisor = await _context.Supervisors
            .FirstOrDefaultAsync(s => s.UserId.ToString() == userId);

        if (supervisor == null)
        {
            TempData["ErrorMessage"] = "⚠️ Supervisor account not found!";
            return RedirectToAction("Index");
        }

        var meetings = await _context.Meetings
            .Where(m => m.SupervisorId == supervisor.Id)
            .OrderByDescending(m => m.ScheduledAt)
            .ToListAsync();

        return View(meetings);
    }
}
