using BloodDonationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BloodDonationSystem.DAL
{
	public class EmergencyRepository
	{
		private readonly DatabaseHelper _db;
		public EmergencyRepository(DatabaseHelper db) { _db = db; }

		public int Insert(EmergencyRequest e)
		{
			string sql = @"INSERT INTO EmergencyRequests 
                           (PatientName,BloodGroup,Hospital,City,Urgency,UnitsNeeded,Notes,Status,HospitalID)
                           VALUES (@pn,@bg,@h,@c,@u,@un,@nt,'Pending',@hid)";
			var pars = new[]
			{
				new SqlParameter("@pn", e.PatientName),
				new SqlParameter("@bg", e.BloodGroup),
				new SqlParameter("@h", (object)e.Hospital ?? ""),
				new SqlParameter("@c", e.City),
				new SqlParameter("@u", e.Urgency),
				new SqlParameter("@un", e.UnitsNeeded),
				new SqlParameter("@nt", (object)e.Notes ?? DBNull.Value),
				new SqlParameter("@hid", (object)e.HospitalID ?? DBNull.Value)
			};
			return _db.ExecuteNonQuery(sql, pars);
		}

		public List<EmergencyRequest> GetAll()
		{
			string sql = @"SELECT r.*, d.Name AS DonorName, d.Phone AS DonorPhone
                           FROM EmergencyRequests r
                           LEFT JOIN Donors d ON r.AcceptedByDonorID = d.DonorID
                           ORDER BY r.CreatedAt DESC";
			return ToList(_db.ExecuteSelect(sql));
		}

		public List<EmergencyRequest> GetPendingForDonor(string bloodGroup, string city)
		{
			string sql = @"SELECT * FROM EmergencyRequests 
                           WHERE Status='Pending' AND BloodGroup=@bg AND City=@city
                           ORDER BY 
                             CASE Urgency WHEN 'Critical' THEN 1 WHEN 'Urgent' THEN 2 ELSE 3 END,
                             CreatedAt DESC";
			var pars = new[] {
				new SqlParameter("@bg", bloodGroup),
				new SqlParameter("@city", city)
			};
			return ToList(_db.ExecuteSelect(sql, pars));
		}

		public List<EmergencyRequest> GetAcceptedByDonor(int donorId)
		{
			string sql = @"SELECT * FROM EmergencyRequests 
                           WHERE AcceptedByDonorID=@did ORDER BY AcceptedAt DESC";
			var pars = new[] { new SqlParameter("@did", donorId) };
			return ToList(_db.ExecuteSelect(sql, pars));
		}

		/// <summary>Concurrency-safe accept (only updates if still Pending)</summary>
		public bool AcceptRequest(int requestId, int donorId)
		{
			string sql = @"UPDATE EmergencyRequests 
                           SET Status='Accepted', AcceptedByDonorID=@did, AcceptedAt=GETDATE()
                           WHERE RequestID=@rid AND Status='Pending'";
			var pars = new[] {
				new SqlParameter("@rid", requestId),
				new SqlParameter("@did", donorId)
			};
			return _db.ExecuteNonQuery(sql, pars) > 0;
		}

		public int MarkCompleted(int requestId)
		{
			string sql = @"UPDATE EmergencyRequests 
                           SET Status='Completed', CompletedAt=GETDATE()
                           WHERE RequestID=@id AND Status='Accepted'";
			var pars = new[] { new SqlParameter("@id", requestId) };
			return _db.ExecuteNonQuery(sql, pars);
		}

		public EmergencyRequest GetById(int id)
		{
			var pars = new[] { new SqlParameter("@id", id) };
			var dt = _db.ExecuteSelect("SELECT * FROM EmergencyRequests WHERE RequestID=@id", pars);
			if (dt.Rows.Count == 0) return null;
			return ToList(dt)[0];
		}

		private List<EmergencyRequest> ToList(DataTable dt)
		{
			var list = new List<EmergencyRequest>();
			foreach (DataRow r in dt.Rows)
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
					AcceptedDonorName = dt.Columns.Contains("DonorName") && r["DonorName"] != DBNull.Value ? r["DonorName"].ToString() : null,
					AcceptedDonorPhone = dt.Columns.Contains("DonorPhone") && r["DonorPhone"] != DBNull.Value ? r["DonorPhone"].ToString() : null
				});
			}
			return list;
		}
	}
}