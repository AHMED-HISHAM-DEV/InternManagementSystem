using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternManagementSystem.Controllers
{
	public class RatingController : Controller
	{
		private readonly AppDbContext _context;

		public RatingController(AppDbContext context)
		{
			_context = context;
		}
		[HttpGet]
		public IActionResult Rate(Guid internId)
		{
			// Load intern with related supervisors
			var intern = _context.Interns
				.Include(i => i.SupervisorRatings)
					.ThenInclude(t => t.Supervisor)
				.FirstOrDefault(i => i.Id == internId);

			if (intern == null)
			{
				return NotFound("Intern not found.");
			}

			var supervisor = _context.Supervisors.FirstOrDefault();


			if (supervisor == null)
			{
				return NotFound("No assigned supervisor found for this intern.");
			}

			var viewModel = new SupervisorRatingInternViewModel
			{
				InternId = intern.Id,
				SupervisorId = supervisor.Id,
				Supervisor = supervisor,
				Intern = intern,
			};

			return View(viewModel); // Return a view where the intern can rate their supervisor
		}


		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Rate(SupervisorRatingInternViewModel model)
		{
			if (!ModelState.IsValid)
			{
				// Optionally reload Supervisor & Intern for redisplay if model invalid
				model.Supervisor = _context.Supervisors.FirstOrDefault(s => s.Id == model.SupervisorId);
				model.Intern = _context.Interns.FirstOrDefault(i => i.Id == model.InternId);
				return View(model);
			}

			var rating = new SupervisorRatings
			{
				Rating = model.Rating,
				Comment = model.Comment,
				SupervisorId = model.SupervisorId,
				InternId = model.InternId,
			};

			_context.SupervisorRatings.Add(rating);
			_context.SaveChanges();

			TempData["Success"] = "Rating submitted successfully!";
			return RedirectToAction("Rate", new { internId = model.InternId }); // or to another page
		}

		[HttpGet]
		public async Task<IActionResult> ViewRatings(Guid superId)
		{
			var rating = await _context.SupervisorRatings
				.Include(r => r.Supervisor)
				.Include(r => r.Intern)
				.FirstOrDefaultAsync(r => r.SupervisorId == superId);

			if (rating == null)
				return Content("<h1>No Ratings!<h1/>", "text/html");

			var model = new SupervisorRatingInternViewModel
			{
				Rating = rating.Rating,
				Comment = rating.Comment,
				SupervisorId = rating.SupervisorId,
				Supervisor = rating.Supervisor,
				InternId = rating.InternId,
				Intern = rating.Intern,
				RatingDate = rating.RatingData 
			};

			return View(model);
		}
		[HttpGet]
		public async Task<IActionResult> ViewAllRatings()
		{
			var ratings = await _context.SupervisorRatings
				.Include(r => r.Supervisor)
				.Include(r => r.Intern)
				.Select(r => new SupervisorRatingInternViewModel
				{
					Rating = r.Rating,
					Comment = r.Comment,
					RatingDate = r.RatingData,
					Supervisor = r.Supervisor,
					Intern = r.Intern
				})
				.ToListAsync();

			return View(ratings);
		}


	}
}
