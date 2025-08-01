using InternManagementSystem.Data;
using InternManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Linq;

namespace InternManagementSystem.Controllers
{
    [Authorize(Roles = "Supervisor")]
    public class MeetingsController : Controller
    {
        private readonly AppDbContext _context;

        public MeetingsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult MyMeetings()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim.Value);
            var supervisor = _context.Supervisors.FirstOrDefault(s => s.UserId == userId);
            if (supervisor == null) return Unauthorized();

            var meetings = _context.Meetings
                .Where(m => m.SupervisorId == supervisor.Id)
                .OrderByDescending(m => m.ScheduledAt)
                .ToList();

            return View(meetings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RespondToMeeting(Guid meetingId, string action, string? reason)
        {
            var meeting = _context.Meetings.FirstOrDefault(m => m.Id == meetingId);
            if (meeting == null)
                return NotFound();

            if (action == "accept")
            {
                meeting.Status = "Accepted";
                meeting.RejectionReason = null;
            }
            else if (action == "reject")
            {
                meeting.Status = "Rejected";
                meeting.RejectionReason = reason;
            }

            _context.SaveChanges();
            return RedirectToAction("MyMeetings");
        }
        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : (Guid?)null;
        }
    }
}
