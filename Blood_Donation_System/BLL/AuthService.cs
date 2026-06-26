using BloodDonationSystem.DAL;
using BloodDonationSystem.Models;
using BloodDonationSystem.Utils;
using System;
using System.Data.SqlClient;

namespace BloodDonationSystem.BLL
{
	public class AuthService
	{
		private readonly UserRepository _repo;
		private readonly DonorRepository _donorRepo;
		private readonly DatabaseHelper _db;

		public AuthService(UserRepository repo, DonorRepository donorRepo, DatabaseHelper db)
		{
			_repo = repo;
			_donorRepo = donorRepo;
			_db = db;
		}

		public User Login(string username, string password)
		{
			if (!Validator.IsNotEmpty(username)) throw new ArgumentException("Username required");
			if (!Validator.IsNotEmpty(password)) throw new ArgumentException("Password required");
			return _repo.ValidateLogin(username, password);
		}

		public int RegisterDonor(Donor donor, string username, string password)
		{
			Validator.AssertDonor(donor.Name, donor.Age, donor.BloodGroup, donor.City, donor.Phone);
			if (!Validator.IsNotEmpty(username)) throw new ArgumentException("Username required");
			if (password == null || password.Length < 6) throw new ArgumentException("Password must be at least 6 characters");

			// Check duplicate username
			var checkSql = "SELECT COUNT(*) FROM Users WHERE Username=@u";
			var checkPars = new[] { new SqlParameter("@u", username) };
			var dt = _db.ExecuteSelect(checkSql, checkPars);
			if (Convert.ToInt32(dt.Rows[0][0]) > 0)
				throw new ArgumentException("Username already taken");

			// Insert donor
			int donorId = _donorRepo.InsertReturnId(donor);

			// Insert user account
			var userSql = "INSERT INTO Users (Username, Password, Role, LinkedID) VALUES (@u, @p, 'Donor', @lid)";
			var userPars = new[]
			{
				new SqlParameter("@u", username),
				new SqlParameter("@p", password),
				new SqlParameter("@lid", donorId)
			};
			_db.ExecuteNonQuery(userSql, userPars);

			return donorId;
		}
	}
}