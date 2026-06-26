/// @file Hospital.cs
/// @brief Model representing a registered hospital that may submit blood requests.
using System;

namespace BloodDonationSystem.Models
{
	/// <summary>
	/// Represents a hospital registered in the Blood Donation System.
	/// Hospitals must be approved by an admin (<see cref="IsApproved"/> = <c>true</c>)
	/// before they can log in and create emergency blood requests.
	/// </summary>
	public class Hospital
	{
		/// <summary>Primary key in the Hospitals table.</summary>
		public int HospitalID { get; set; }

		/// <summary>Official name of the hospital.</summary>
		public string Name { get; set; }

		/// <summary>Physical street address of the hospital.</summary>
		public string Address { get; set; }

		/// <summary>City where the hospital is located. Propagated to emergency requests it creates.</summary>
		public string City { get; set; }

		/// <summary>
		/// Contact phone number in Pakistan format (03XXXXXXXXX).
		/// Validated by <see cref="BloodDonationSystem.Utils.Validator.IsValidPhone"/>.
		/// </summary>
		public string Phone { get; set; }

		/// <summary>Government-issued license number that uniquely identifies the hospital.</summary>
		public string LicenseNumber { get; set; }

		/// <summary>Name of the designated contact person at the hospital.</summary>
		public string ContactPerson { get; set; }

		/// <summary>Email address used for correspondence with the hospital.</summary>
		public string Email { get; set; }

		/// <summary>
		/// Approval status set by an admin.
		/// <c>false</c> = pending review; <c>true</c> = approved and can log in.
		/// </summary>
		public bool IsApproved { get; set; }

		/// <summary>Timestamp when the hospital registration record was created.</summary>
		public DateTime CreatedAt { get; set; }
	}
}
