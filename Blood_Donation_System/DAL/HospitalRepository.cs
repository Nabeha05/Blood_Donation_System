using BloodDonationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BloodDonationSystem.DAL
{
	public class HospitalRepository
	{
		private readonly DatabaseHelper _db;
		public HospitalRepository(DatabaseHelper db) { _db = db; }

		public List<Hospital> GetAll()
		{
			var dt = _db.ExecuteSelect("SELECT * FROM Hospitals ORDER BY CreatedAt DESC");
			return ToList(dt);
		}

		public List<Hospital> GetPending()
		{
			var dt = _db.ExecuteSelect("SELECT * FROM Hospitals WHERE IsApproved=0 ORDER BY CreatedAt DESC");
			return ToList(dt);
		}

		public Hospital GetById(int id)
		{
			var pars = new[] { new SqlParameter("@id", id) };
			var dt = _db.ExecuteSelect("SELECT * FROM Hospitals WHERE HospitalID=@id", pars);
			if (dt.Rows.Count == 0) return null;
			return ToList(dt)[0];
		}

		public int Insert(Hospital h)
		{
			string sql = @"INSERT INTO Hospitals (Name,Address,City,Phone,LicenseNumber,ContactPerson,Email,IsApproved)
                           VALUES (@n,@a,@c,@p,@l,@cp,@e,0);
                           SELECT SCOPE_IDENTITY();";
			var pars = new[]
			{
				new SqlParameter("@n", h.Name),
				new SqlParameter("@a", h.Address),
				new SqlParameter("@c", h.City),
				new SqlParameter("@p", h.Phone),
				new SqlParameter("@l", h.LicenseNumber),
				new SqlParameter("@cp", h.ContactPerson),
				new SqlParameter("@e", h.Email)
			};
			var dt = _db.ExecuteSelect(sql, pars);
			return Convert.ToInt32(dt.Rows[0][0]);
		}

		public int Approve(int id)
		{
			var pars = new[] { new SqlParameter("@id", id) };
			return _db.ExecuteNonQuery("UPDATE Hospitals SET IsApproved=1 WHERE HospitalID=@id", pars);
		}

		public int Reject(int id)
		{
			var pars = new[] { new SqlParameter("@id", id) };
			// Delete the hospital and any associated user account
			_db.ExecuteNonQuery("DELETE FROM Users WHERE Role='Hospital' AND LinkedID=@id", pars);
			return _db.ExecuteNonQuery("DELETE FROM Hospitals WHERE HospitalID=@id", pars);
		}

		private List<Hospital> ToList(DataTable dt)
		{
			var list = new List<Hospital>();
			foreach (DataRow r in dt.Rows)
			{
				list.Add(new Hospital
				{
					HospitalID = (int)r["HospitalID"],
					Name = r["Name"].ToString(),
					Address = r["Address"].ToString(),
					City = r["City"].ToString(),
					Phone = r["Phone"].ToString(),
					LicenseNumber = r["LicenseNumber"].ToString(),
					ContactPerson = r["ContactPerson"].ToString(),
					Email = r["Email"].ToString(),
					IsApproved = (bool)r["IsApproved"],
					CreatedAt = (DateTime)r["CreatedAt"]
				});
			}
			return list;
		}
	}
}