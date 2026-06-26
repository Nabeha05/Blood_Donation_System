using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace BloodDonationSystem.Controllers
{
	public class DashboardController : Controller
	{
		private readonly DonorService _donorSvc;
		private readonly EmergencyService _emSvc;

		public DashboardController(DonorService d, EmergencyService e)
		{
			_donorSvc = d;
			_emSvc = e;
		}

		public IActionResult Index()
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");

			var donors = _donorSvc.GetAll();
			var reqs = _emSvc.GetAll();

			var stats = new DashboardStats
			{
				TotalDonors = donors.Count,
				AvailableDonors = donors.Count(d => d.Availability),
				OpenRequests = reqs.Count(r => r.Status == "Pending"),
				TotalRequests = reqs.Count
			};

			ViewBag.RecentDonors = donors.Take(5).ToList();
			ViewBag.RecentRequests = reqs.Take(5).ToList();
			ViewBag.Username = HttpContext.Session.GetString("Username");

			return View(stats);
		}
	}
}