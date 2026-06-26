/// @file EmergencyRequest.cs
/// @brief Model representing an emergency blood request with full lifecycle tracking.
using System;

namespace BloodDonationSystem.Models
{
	/// <summary>
	/// Represents an emergency blood request created by a hospital.
	/// Lifecycle: <c>Pending</c> → <c>Accepted</c> (donor volunteers) → <c>Completed</c> (admin confirms).
	/// </summary>
	public class EmergencyRequest
	{
		/// <summary>Primary key in the EmergencyRequests table.</summary>
		public int RequestID { get; set; }

		/// <summary>Name of the patient who requires blood.</summary>
		public string PatientName { get; set; }

		/// <summary>Required blood group (e.g., O+, AB-). Must match an available donor's blood group.</summary>
		public string BloodGroup { get; set; }

		/// <summary>
		/// Hospital name. Kept as a denormalized string for backward compatibility;
		/// the authoritative FK is <see cref="HospitalID"/>.
		/// </summary>
		public string Hospital { get; set; }

		/// <summary>City where blood is needed. Used to filter matching available donors.</summary>
		public string City { get; set; }

		/// <summary>
		/// Urgency level that controls sort order on the donor dashboard.
		/// Expected values: <c>"Critical"</c>, <c>"Urgent"</c>, or <c>"Normal"</c>.
		/// </summary>
		public string Urgency { get; set; }

		/// <summary>
		/// Current lifecycle status.
		/// Valid values: <c>"Pending"</c>, <c>"Accepted"</c>, <c>"Completed"</c>, <c>"Cancelled"</c>.
		/// </summary>
		public string Status { get; set; }

		/// <summary>Timestamp when the request was submitted.</summary>
		public DateTime CreatedAt { get; set; }

		/// <summary>Foreign key referencing the Hospitals table. Null for legacy requests created without a hospital account.</summary>
		public int? HospitalID { get; set; }

		/// <summary>Number of blood units required. Minimum value is 1.</summary>
		public int UnitsNeeded { get; set; }

		/// <summary>Optional clinical notes or additional context for the donor.</summary>
		public string Notes { get; set; }

		/// <summary>Foreign key referencing the Donors table for the donor who accepted this request. Null while still Pending.</summary>
		public int? AcceptedByDonorID { get; set; }

		/// <summary>Timestamp when a donor accepted the request. Null while still Pending.</summary>
		public DateTime? AcceptedAt { get; set; }

		/// <summary>Timestamp when an admin marked the request as completed. Null until then.</summary>
		public DateTime? CompletedAt { get; set; }

		/// <summary>
		/// Donor's full name populated via a LEFT JOIN in repository queries.
		/// Not a database column; null when no donor has accepted.
		/// </summary>
		public string AcceptedDonorName { get; set; }

		/// <summary>
		/// Donor's phone number populated via a LEFT JOIN in repository queries.
		/// Not a database column; null when no donor has accepted.
		/// </summary>
		public string AcceptedDonorPhone { get; set; }
	}
}
