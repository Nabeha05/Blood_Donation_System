using BloodDonationSystem.BLL;
using BloodDonationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSystem.Controllers
{
	public class DonorsController : Controller
	{
		private readonly DonorService _svc;
		private readonly PythonRunner _python;

		public DonorsController(DonorService svc, PythonRunner python)
		{
			_svc = svc;
			_python = python;
		}

		public IActionResult Index()
		{
			CheckAuth();
			return View(_svc.GetAll());
		}

		[HttpGet]
		public IActionResult Register()
		{
			CheckAuth();
			return View();
		}

		[HttpPost]
		public IActionResult Register(Donor donor)
		{
			CheckAuth();
			try
			{
				_svc.Register(donor);
				TempData["Success"] = "Donor registered successfully!";
				return RedirectToAction("Index");
			}
			catch (System.Exception ex)
			{
				ViewBag.Error = ex.Message;
				return View(donor);
			}
		}

		[HttpGet]
		public IActionResult Search() => View();

		[HttpPost]
		public IActionResult Search(string bloodGroup, string city)
		{
			var results = _svc.Search(bloodGroup, city);
			ViewBag.BloodGroup = bloodGroup;
			ViewBag.City = city;

			// Optimized Python match
			try
			{
				string pythonJson = _python.RunMatcher(bloodGroup, city);
				ViewBag.PythonMatch = pythonJson;
			}
			catch (System.Exception ex)
			{
				ViewBag.PythonError = ex.Message;
			}

			return View("SearchResults", results);
		}

		public IActionResult Delete(int id)
		{
			_svc.Delete(id);
			return RedirectToAction("Index");
		}

		private void CheckAuth()
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
				Response.Redirect("/Account/Login");
		}
	}
}