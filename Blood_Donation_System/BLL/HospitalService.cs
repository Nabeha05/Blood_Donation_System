using BloodDonationSystem.DAL;
using BloodDonationSystem.Models;
using BloodDonationSystem.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BloodDonationSystem.BLL
{
	public class HospitalService
	{
		private readonly HospitalRepository _repo;
		private readonly DatabaseHelper _db;

		public HospitalService(HospitalRepository repo, DatabaseHelper db)
		{
			_repo = repo;
			_db = db;
		}

		public List<Hospital> GetAll() => _repo.GetAll();
		public List<Hospital> GetPending() => _repo.GetPending();
		public Hospital GetById(int id) => _repo.GetById(id);

		public int Register(Hospital h, string username, string password)
		{
			if (!Validator.IsNotEmpty(h.Name)) throw new ArgumentException("Hospital name required");
			if (!Validator.IsNotEmpty(h.Address)) throw new ArgumentException("Address required");
			if (!Validator.IsNotEmpty(h.City)) throw new ArgumentException("City required");
			if (!Validator.IsValidPhone(h.Phone)) throw new ArgumentException("Phone must be 03XXXXXXXXX");
			if (!Validator.IsNotEmpty(h.LicenseNumber)) throw new ArgumentException("License number required");
			if (!Validator.IsNotEmpty(h.Email)) throw new ArgumentException("Email required");
			if (!Validator.IsNotEmpty(username)) throw new ArgumentException("Username required");
			if (!Validator.IsNotEmpty(password) || password.Length < 6)
				throw new ArgumentException("Password must be at least 6 characters");

			// Check duplicate username
			var checkSql = "SELECT COUNT(*) FROM Users WHERE Username=@u";
			var checkPars = new[] { new SqlParameter("@u", username) };
			var dt = _db.ExecuteSelect(checkSql, checkPars);
			if (Convert.ToInt32(dt.Rows[0][0]) > 0)
				throw new ArgumentException("Username already taken");

			// Insert hospital
			int hospitalId = _repo.Insert(h);

			// Create login account for hospital
			var userSql = @"INSERT INTO Users (Username, Password, Role, LinkedID) 
                            VALUES (@u, @p, 'Hospital', @lid)";
			var userPars = new[]
			{
				new SqlParameter("@u", username),
				new SqlParameter("@p", password),
				new SqlParameter("@lid", hospitalId)
			};
			_db.ExecuteNonQuery(userSql, userPars);

			return hospitalId;
		}

		public int Approve(int hospitalId) => _repo.Approve(hospitalId);
		public int Reject(int hospitalId) => _repo.Reject(hospitalId);

		public List<EmergencyRequest> GetRequestsByHospital(int hospitalId)
		{
			string sql = @"SELECT r.*, d.Name AS DonorName, d.Phone AS DonorPhone
                           FROM EmergencyRequests r
                           LEFT JOIN Donors d ON r.AcceptedByDonorID = d.DonorID
                           WHERE r.HospitalID = @hid
                           ORDER BY r.CreatedAt DESC";
			var pars = new[] { new SqlParameter("@hid", hospitalId) };
			var dt = _db.ExecuteSelect(sql, pars);

			var list = new List<EmergencyRequest>();
			foreach (System.Data.DataRow r in dt.Rows)
			{
				list.Add(new EmergencyRequest
				{
					RequestID = (int)r["RequestID"],
					PatientName = r["PatientName"].ToString(),
					BloodGroup = r["BloodGroup"].ToString(),
					Hospital = r["Hospital"]?.ToString() ?? "",
					City = r["City"].ToString(),
					Urgency = r["Urgency"].ToString(),
					Status = r["Status"].ToString(),
					CreatedAt = (DateTime)r["CreatedAt"],
					HospitalID = r["HospitalID"] == DBNull.Value ? (int?)null : (int)r["HospitalID"],
					UnitsNeeded = r["UnitsNeeded"] == DBNull.Value ? 1 : (int)r["UnitsNeeded"],
					Notes = r["Notes"] == DBNull.Value ? null : r["Notes"].ToString(),
					AcceptedByDonorID = r["AcceptedByDonorID"] == DBNull.Value ? (int?)null : (int)r["AcceptedByDonorID"],
					AcceptedAt = r["AcceptedAt"] == DBNull.Value ? (DateTime?)null : (DateTime)r["AcceptedAt"],
					CompletedAt = r["CompletedAt"] == DBNull.Value ? (DateTime?)null : (DateTime)r["CompletedAt"],
					AcceptedDonorName = r["DonorName"] == DBNull.Value ? null : r["DonorName"].ToString(),
					AcceptedDonorPhone = r["DonorPhone"] == DBNull.Value ? null : r["DonorPhone"].ToString()
				});
			}
			return list;
		}
	}
}