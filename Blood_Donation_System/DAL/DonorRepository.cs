/// @file DonorRepository.cs
/// @brief Data access layer for the Donors table — full CRUD plus search and availability toggle.
using BloodDonationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BloodDonationSystem.DAL
{
	/// <summary>
	/// Provides database operations for the <c>Donors</c> table.
	/// All methods delegate to <see cref="DatabaseHelper"/> for connection management.
	/// </summary>
	public class DonorRepository
	{
		/// <summary>Shared database helper injected via constructor.</summary>
		private readonly DatabaseHelper _db;

		/// <summary>
		/// Initializes the repository with the shared database helper.
		/// </summary>
		/// <param name="db">Database helper instance provided by DI.</param>
		public DonorRepository(DatabaseHelper db) { _db = db; }

		/// <summary>
		/// Retrieves all donors ordered by most recently added first.
		/// </summary>
		/// <returns>List of all <see cref="Donor"/> records.</returns>
		public List<Donor> GetAll()
		{
			var dt = _db.ExecuteSelect("SELECT * FROM Donors ORDER BY DonorID DESC");
			return ToList(dt);
		}

		/// <summary>
		/// Searches for available donors matching a specific blood group and city.
		/// Only donors with <c>Availability = 1</c> are returned.
		/// </summary>
		/// <param name="blood">Blood group to filter by (e.g., <c>"O+"</c>).</param>
		/// <param name="city">City to filter by (exact match, case-sensitive).</param>
		/// <returns>List of matching available <see cref="Donor"/> records.</returns>
		public List<Donor> Search(string blood, string city)
		{
			string sql = @"SELECT * FROM Donors WHERE BloodGroup=@bg AND City=@city AND Availability=1";
			var pars = new[] {
				new SqlParameter("@bg", blood),
				new SqlParameter("@city", city)
			};
			return ToList(_db.ExecuteSelect(sql, pars));
		}

		/// <summary>
		/// Inserts a new donor record. Does not return the generated ID.
		/// Use <see cref="InsertReturnId"/> when the new ID is needed immediately.
		/// </summary>
		/// <param name="d">Donor object containing the values to insert.</param>
		/// <returns>Number of rows affected (1 on success).</returns>
		public int Insert(Donor d)
		{
			string sql = @"INSERT INTO Donors (Name,Age,BloodGroup,City,Phone,LastDonationDate,Availability)
                           VALUES (@n,@a,@b,@c,@p,@l,@av)";
			var pars = new[]
			{
				new SqlParameter("@n", d.Name),
				new SqlParameter("@a", d.Age),
				new SqlParameter("@b", d.BloodGroup),
				new SqlParameter("@c", d.City),
				new SqlParameter("@p", d.Phone),
				new SqlParameter("@l", (object)d.LastDonationDate ?? DBNull.Value),
				new SqlParameter("@av", d.Availability)
			};
			return _db.ExecuteNonQuery(sql, pars);
		}

		/// <summary>
		/// Deletes a donor record by primary key.
		/// </summary>
		/// <param name="id">The <c>DonorID</c> of the record to delete.</param>
		/// <returns>Number of rows affected (1 on success, 0 if not found).</returns>
		public int Delete(int id)
		{
			var pars = new[] { new SqlParameter("@id", id) };
			return _db.ExecuteNonQuery("DELETE FROM Donors WHERE DonorID=@id", pars);
		}

		/// <summary>
		/// Fetches a single donor by primary key.
		/// </summary>
		/// <param name="id">The <c>DonorID</c> to look up.</param>
		/// <returns>The matching <see cref="Donor"/>, or <c>null</c> if not found.</returns>
		public Donor GetById(int id)
		{
			var pars = new[] { new SqlParameter("@id", id) };
			var dt = _db.ExecuteSelect("SELECT * FROM Donors WHERE DonorID=@id", pars);
			if (dt.Rows.Count == 0) return null;
			return ToList(dt)[0];
		}

		/// <summary>
		/// Updates the <c>Availability</c> flag for a donor without touching other fields.
		/// </summary>
		/// <param name="donorId">Target donor's primary key.</param>
		/// <param name="available"><c>true</c> to mark available; <c>false</c> to mark unavailable.</param>
		/// <returns>Number of rows affected (1 on success).</returns>
		public int ToggleAvailability(int donorId, bool available)
		{
			string sql = "UPDATE Donors SET Availability=@av WHERE DonorID=@id";
			var pars = new[]
			{
				new SqlParameter("@av", available),
				new SqlParameter("@id", donorId)
			};
			return _db.ExecuteNonQuery(sql, pars);
		}

		/// <summary>
		/// Inserts a donor and returns the database-generated <c>DonorID</c> via <c>SCOPE_IDENTITY()</c>.
		/// Used during donor self-registration so the new ID can be linked to a <c>Users</c> row.
		/// </summary>
		/// <param name="donor">Donor object containing the values to insert.</param>
		/// <returns>The auto-generated <c>DonorID</c> of the inserted record.</returns>
		public int InsertReturnId(Donor donor)
		{
			string sql = @"INSERT INTO Donors (Name,Age,BloodGroup,City,Phone,LastDonationDate,Availability)
                           VALUES (@n,@a,@b,@c,@p,@l,@av);
                           SELECT SCOPE_IDENTITY();";
			var pars = new[]
			{
				new SqlParameter("@n", donor.Name),
				new SqlParameter("@a", donor.Age),
				new SqlParameter("@b", donor.BloodGroup),
				new SqlParameter("@c", donor.City),
				new SqlParameter("@p", donor.Phone),
				new SqlParameter("@l", (object)donor.LastDonationDate ?? DBNull.Value),
				new SqlParameter("@av", donor.Availability)
			};
			var dt = _db.ExecuteSelect(sql, pars);
			return Convert.ToInt32(dt.Rows[0][0]);
		}

		/// <summary>
		/// Converts a <see cref="DataTable"/> returned by the database into a typed list of donors.
		/// Handles <c>DBNull</c> for nullable <c>LastDonationDate</c>.
		/// </summary>
		/// <param name="dt">Raw DataTable from a SELECT query on the Donors table.</param>
		/// <returns>Strongly-typed list of <see cref="Donor"/> objects.</returns>
		private List<Donor> ToList(DataTable dt)
		{
			var list = new List<Donor>();
			foreach (DataRow r in dt.Rows)
			{
				list.Add(new Donor
				{
					DonorID = (int)r["DonorID"],
					Name = r["Name"].ToString(),
					Age = (int)r["Age"],
					BloodGroup = r["BloodGroup"].ToString(),
					City = r["City"].ToString(),
					Phone = r["Phone"].ToString(),
					LastDonationDate = r["LastDonationDate"] == DBNull.Value
									   ? (DateTime?)null : (DateTime)r["LastDonationDate"],
					Availability = (bool)r["Availability"]
				});
			}
			return list;
		}
	}
}
