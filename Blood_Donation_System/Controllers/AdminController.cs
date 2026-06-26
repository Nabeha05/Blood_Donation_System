using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
	public class AdminController : Controller
	{
		private readonly HospitalService _hospitalSvc;

		public AdminController(HospitalService h) { _hospitalSvc = h; }

		[HttpGet]
		public IActionResult RegisterHospital()
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");
			return View();
		}

		[HttpPost]
		public IActionResult RegisterHospital(Hospital hospital, string username, string password)
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");
			try
			{
				int hospitalId = _hospitalSvc.Register(hospital, username, password);
				_hospitalSvc.Approve(hospitalId);
				TempData["Success"] = $"Hospital '{hospital.Name}' registered and approved successfully!";
				return RedirectToAction("Index", "Dashboard");
			}
			catch (System.Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View(hospital);
			}
		}

		public IActionResult Hospitals()
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");

			return View(_hospitalSvc.GetAll());
		}

		public IActionResult ApproveHospital(int id)
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");

			_hospitalSvc.Approve(id);
			TempData["Success"] = "Hospital approved!";
			return RedirectToAction("Hospitals");
		}

		public IActionResult RejectHospital(int id)
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return RedirectToAction("Login", "Account");

			_hospitalSvc.Reject(id);
			TempData["Success"] = "Hospital rejected.";
			return RedirectToAction("Hospitals");
		}
	}
}