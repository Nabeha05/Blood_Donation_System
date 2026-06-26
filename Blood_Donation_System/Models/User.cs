/// @file User.cs
/// @brief Model representing an authenticated system user with a role-based access level.
using System;

namespace BloodDonationSystem.Models
{
	/// <summary>
	/// Represents a system user. <c>Role</c> determines which panel the user can access:
	/// <list type="bullet">
	///   <item><description><c>"Admin"</c> — full admin panel</description></item>
	///   <item><description><c>"Donor"</c> — donor portal; <see cref="LinkedID"/> points to <c>Donors.DonorID</c></description></item>
	///   <item><description><c>"Hospital"</c> — hospital panel; <see cref="LinkedID"/> points to <c>Hospitals.HospitalID</c></description></item>
	/// </list>
	/// </summary>
	public class User
	{
		/// <summary>Primary key in the Users table.</summary>
		public int UserID { get; set; }

		/// <summary>Unique login identifier chosen during registration.</summary>
		public string Username { get; set; }

		/// <summary>Plain-text password stored in the database (not hashed in current implementation).</summary>
		public string Password { get; set; }

		/// <summary>Role that controls routing after login. One of: <c>"Admin"</c>, <c>"Donor"</c>, <c>"Hospital"</c>.</summary>
		public string Role { get; set; }

		/// <summary>Timestamp when the account was created.</summary>
		public DateTime CreatedAt { get; set; }

		/// <summary>
		/// Foreign key linking this user to either the Donors or Hospitals table.
		/// Null for Admin accounts. Stored in session as <c>"LinkedID"</c>.
		/// </summary>
		public int? LinkedID { get; set; }
	}
}
