using BloodDonationSystem.DAL;
using BloodDonationSystem.Models;
using BloodDonationSystem.Utils;
using System.Collections.Generic;

namespace BloodDonationSystem.BLL
{
	public class DonorService
	{
		private readonly DonorRepository _repo;
		public DonorService(DonorRepository repo) { _repo = repo; }

		public int Register(Donor d)
		{
			Validator.AssertDonor(d.Name, d.Age, d.BloodGroup, d.City, d.Phone);
			return _repo.Insert(d);
		}

		public List<Donor> GetAll() => _repo.GetAll();
		public int Delete(int id) => _repo.Delete(id);

		public List<Donor> Search(string bloodGroup, string city)
		{
			string key = $"search:{bloodGroup}:{city}";
			var cached = CacheHelper.Get<List<Donor>>(key);
			if (cached != null) return cached;
			var fresh = _repo.Search(bloodGroup, city);
			CacheHelper.Set(key, fresh);
			return fresh;
		}

		public Donor GetById(int id) => _repo.GetById(id);

		public int ToggleAvailability(int donorId, bool available) =>
			_repo.ToggleAvailability(donorId, available);
	}
}