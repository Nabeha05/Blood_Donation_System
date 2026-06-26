using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
	public class HospitalController : Controller
	{
		private readonly HospitalService _hospitalSvc;
		private readonly EmergencyService _emSvc;

		public HospitalController(HospitalService hospitalSvc, EmergencyService emSvc)
		{
			_hospitalSvc = hospitalSvc;
			_emSvc = emSvc;
		}

		// Hospital Dashboard
		public IActionResult Dashboard()
		{
			if (!IsHospital()) return RedirectToAction("Login", "Account");

			int hospitalId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			var hospital = _hospitalSvc.GetById(hospitalId);
			if (hospital == null) return RedirectToAction("Login", "Account");
			var requests = _hospitalSvc.GetRequestsByHospital(hospitalId);

			ViewBag.Hospital = hospital;
			ViewBag.PendingCount = requests.FindAll(r => r.Status == "Pending").Count;
			ViewBag.AcceptedCount = requests.FindAll(r => r.Status == "Accepted").Count;
			ViewBag.CompletedCount = requests.FindAll(r => r.Status == "Completed").Count;

			return View(requests);
		}

		[HttpGet]
		public IActionResult CreateRequest()
		{
			if (!IsHospital()) return RedirectToAction("Login", "Account");
			return View();
		}

		[HttpPost]
		public IActionResult CreateRequest(EmergencyRequest req)
		{
			if (!IsHospital()) return RedirectToAction("Login", "Account");

			try
			{
				int hospitalId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
				var hospital = _hospitalSvc.GetById(hospitalId);
				if (hospital == null) throw new System.Exception("Hospital not found");

				req.HospitalID = hospitalId;
				req.Hospital = hospital.Name;
				req.City = hospital.City;

				_emSvc.Create(req);
				TempData["Success"] = "Emergency request created!";
				return RedirectToAction("MyRequests");
			}
			catch (System.Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View(req);
			}
		}

		public IActionResult MyRequests()
		{
			if (!IsHospital()) return RedirectToAction("Login", "Account");

			int hospitalId = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			var requests = _hospitalSvc.GetRequestsByHospital(hospitalId);
			return View(requests);
		}

		private bool IsHospital()
		{
			return HttpContext.Session.GetString("Role") == "Hospital";
		}
	}
}