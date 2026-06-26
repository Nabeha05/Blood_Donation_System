using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
	public class EmergencyController : Controller
	{
		private readonly EmergencyService _svc;
		public EmergencyController(EmergencyService svc) { _svc = svc; }

		public IActionResult Index()
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");

			return View(_svc.GetAll());
		}

		public IActionResult MarkCompleted(int id)
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");

			_svc.MarkCompleted(id);
			TempData["Success"] = "Request marked as completed.";
			return RedirectToAction("Index");
		}
	}
}