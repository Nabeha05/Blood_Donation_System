using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
	public class AccountController : Controller
	{
		private readonly AuthService _auth;
		private readonly HospitalService _hospitalSvc;

		public AccountController(AuthService auth, HospitalService hospitalSvc)
		{
			_auth = auth;
			_hospitalSvc = hospitalSvc;
		}

		[HttpGet]
		public IActionResult Login() => View();

		[HttpPost]
		public IActionResult Login(string username, string password)
		{
			try
			{
				var user = _auth.Login(username, password);
				if (user == null)
				{
					ViewBag.Error = "Invalid username or password";
					return View();
				}

				// Hospital check approval
				if (user.Role == "Hospital" && user.LinkedID.HasValue)
				{
					var h = _hospitalSvc.GetById(user.LinkedID.Value);
					if (h == null || !h.IsApproved)
					{
						ViewBag.Error = "Your hospital account is pending admin approval.";
						return View();
					}
				}

				HttpContext.Session.SetString("Username", user.Username);
				HttpContext.Session.SetString("Role", user.Role);
				if (user.LinkedID.HasValue)
					HttpContext.Session.SetInt32("LinkedID", user.LinkedID.Value);

				// ROLE-BASED REDIRECT
				if (user.Role == "Admin")
					return RedirectToAction("Index", "Dashboard");
				else if (user.Role == "Hospital")
					return RedirectToAction("Dashboard", "Hospital");
				else if (user.Role == "Donor")
					return RedirectToAction("Dashboard", "Donor");
				else
					return RedirectToAction("Index", "Dashboard");
			}
			catch (System.Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View();
			}
		}

		[HttpGet]
		public IActionResult AdminLogin() => View();

		[HttpPost]
		public IActionResult AdminLogin(string username, string password)
		{
			try
			{
				var user = _auth.Login(username, password);
				if (user == null) { ViewBag.Error = "Invalid username or password"; return View(); }
				if (user.Role != "Admin") { ViewBag.Error = "This panel is for Admins only"; return View(); }

				HttpContext.Session.SetString("Username", user.Username);
				HttpContext.Session.SetString("Role", user.Role);
				return RedirectToAction("Index", "Dashboard");
			}
			catch (System.Exception ex) { ViewBag.Error = ex.Message; return View(); }
		}

		[HttpGet]
		public IActionResult HospitalLogin() => View();

		[HttpPost]
		public IActionResult HospitalLogin(string username, string password)
		{
			try
			{
				var user = _auth.Login(username, password);
				if (user == null) { ViewBag.Error = "Invalid username or password"; return View(); }
				if (user.Role != "Hospital") { ViewBag.Error = "This panel is for Hospitals only"; return View(); }

				var h = _hospitalSvc.GetById(user.LinkedID ?? 0);
				if (h == null || !h.IsApproved) { ViewBag.Error = "Your account is pending admin approval."; return View(); }

				HttpContext.Session.SetString("Username", user.Username);
				HttpContext.Session.SetString("Role", user.Role);
				if (user.LinkedID.HasValue) HttpContext.Session.SetInt32("LinkedID", user.LinkedID.Value);
				return RedirectToAction("Dashboard", "Hospital");
			}
			catch (System.Exception ex) { ViewBag.Error = ex.Message; return View(); }
		}

		[HttpGet]
		public IActionResult DonorPortal() => View();

		[HttpPost]
		public IActionResult DonorLogin(string username, string password)
		{
			try
			{
				var user = _auth.Login(username, password);
				if (user == null) { TempData["LoginError"] = "Invalid username or password"; return RedirectToAction("DonorPortal"); }
				if (user.Role != "Donor") { TempData["LoginError"] = "This panel is for Donors only"; return RedirectToAction("DonorPortal"); }

				HttpContext.Session.SetString("Username", user.Username);
				HttpContext.Session.SetString("Role", user.Role);
				if (user.LinkedID.HasValue) HttpContext.Session.SetInt32("LinkedID", user.LinkedID.Value);
				return RedirectToAction("Dashboard", "Donor");
			}
			catch (System.Exception ex) { TempData["LoginError"] = ex.Message; return RedirectToAction("DonorPortal"); }
		}

		[HttpGet]
		public IActionResult RegisterHospital() => View();

		[HttpPost]
		public IActionResult RegisterHospital(Hospital hospital, string username, string password)
		{
			try
			{
				_hospitalSvc.Register(hospital, username, password);
				TempData["Success"] = "Hospital registered! Wait for admin approval to login.";
				return RedirectToAction("Login");
			}
			catch (System.Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View(hospital);
			}
		}

		[HttpGet]
		public IActionResult RegisterDonor() => RedirectToAction("DonorPortal");

		[HttpPost]
		public IActionResult RegisterDonor(Donor donor, string username, string password)
		{
			try
			{
				_auth.RegisterDonor(donor, username, password);
				TempData["Success"] = "Registration successful! You can now login.";
				TempData["OpenLogin"] = true;
				return RedirectToAction("DonorPortal");
			}
			catch (System.Exception ex)
			{
				TempData["RegisterError"] = ex.Message;
				return RedirectToAction("DonorPortal");
			}
		}
		public IActionResult Logout()
		{
			HttpContext.Session.Clear();
			return RedirectToAction("Login");
		}
	}
}
