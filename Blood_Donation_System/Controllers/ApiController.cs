using BloodDonationSystem.BLL;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace BloodDonationSystem.Controllers
{
	public class ApiController : Controller
	{
		private readonly EmergencyService _emSvc;
		private readonly HospitalService _hospitalSvc;

		public ApiController(EmergencyService em, HospitalService h)
		{
			_emSvc = em;
			_hospitalSvc = h;
		}

		// For Hospital
		[HttpGet]
		public IActionResult HospitalUpdates()
		{
			if (HttpContext.Session.GetString("Role") != "Hospital")
				return Json(new { error = "unauthorized" });

			int hid = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			var requests = _hospitalSvc.GetRequestsByHospital(hid);

			var data = requests.Select(r => new
			{
				requestId = r.RequestID,
				status = r.Status,
				donorName = r.AcceptedDonorName,
				donorPhone = r.AcceptedDonorPhone,
				acceptedAt = r.AcceptedAt?.ToString("dd MMM, HH:mm")
			});
			return Json(data);
		}

		// For Admin
		[HttpGet]
		public IActionResult AdminUpdates()
		{
			if (HttpContext.Session.GetString("Role") != "Admin")
				return Json(new { error = "unauthorized" });

			var requests = _emSvc.GetAll();
			var data = requests.Select(r => new
			{
				requestId = r.RequestID,
				status = r.Status,
				donorName = r.AcceptedDonorName,
				donorPhone = r.AcceptedDonorPhone,
				acceptedAt = r.AcceptedAt?.ToString("dd MMM, HH:mm")
			});
			return Json(data);
		}

		// For Donor
		[HttpGet]
		public IActionResult DonorUpdates()
		{
			if (HttpContext.Session.GetString("Role") != "Donor")
				return Json(new { error = "unauthorized" });

			int did = HttpContext.Session.GetInt32("LinkedID") ?? 0;
			var accepted = _emSvc.GetAcceptedByDonor(did);

			var data = accepted.Select(r => new
			{
				requestId = r.RequestID,
				status = r.Status
			});
			return Json(data);
		}
	}
}