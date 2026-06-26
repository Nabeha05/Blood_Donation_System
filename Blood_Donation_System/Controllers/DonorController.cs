using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace BloodDonationSystem.Controllers
{
	public class DonorController : Controller
	{
		private readonly DonorService _donorSvc;
		private readonly EmergencyService _emSvc;

		public DonorController(DonorService donorSvc, EmergencyService emSvc)
		{
			_donorSvc = donorSvc;
			_emSvc = emSvc;
		}

		public IActionResult Dashboard()
		{
			if (!IsDonor()) return RedirectToAction("Login", "Account");

			int donorId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			var donor = _donorSvc.GetById(donorId);
			var pending = _emSvc.GetPendingForDonor(donorId);
			var accepted = _emSvc.GetAcceptedByDonor(donorId);

			ViewBag.Donor = donor;
			ViewBag.PendingCount = pending.Count;
			ViewBag.AcceptedCount = accepted.Count(r => r.Status == "Accepted");
			ViewBag.CompletedCount = accepted.Count(r => r.Status == "Completed");
			ViewBag.PendingRequests = pending;
			ViewBag.AcceptedRequests = accepted.Where(r => r.Status == "Accepted").ToList();

			return View();
		}

		public IActionResult Profile()
		{
			if (!IsDonor()) return RedirectToAction("Login", "Account");
			int donorId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			return View(_donorSvc.GetById(donorId));
		}

		public IActionResult ToggleAvailability()
		{
			if (!IsDonor()) return RedirectToAction("Login", "Account");
			int donorId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			var donor = _donorSvc.GetById(donorId);
			_donorSvc.ToggleAvailability(donorId, !donor.Availability);
			TempData["Success"] = donor.Availability ? "You're now unavailable" : "You're now available";
			return RedirectToAction("Dashboard");
		}

		public IActionResult MyDonations()
		{
			if (!IsDonor()) return RedirectToAction("Login", "Account");
			int donorId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			return View(_emSvc.GetAcceptedByDonor(donorId));
		}

		public IActionResult Accept(int id)
		{
			if (!IsDonor()) return RedirectToAction("Login", "Account");
			int donorId = HttpContext.Session.GetInt32("LinkedID") ?? 0;

			try
			{
				bool success = _emSvc.AcceptRequest(id, donorId);
				if (success)
					TempData["Success"] = "Request accepted! Hospital has been notified.";
				else
					TempData["Success"] = "Sorry, this request was already accepted by another donor.";
			}
			catch (System.Exception ex)
			{
				TempData["Success"] = "Error: " + ex.Message;
			}
			return RedirectToAction("Dashboard");
		}

		private bool IsDonor() => HttpContext.Session.GetString("Role") == "Donor";
	}
}