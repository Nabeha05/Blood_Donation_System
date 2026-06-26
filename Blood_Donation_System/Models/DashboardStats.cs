/// @file DashboardStats.cs
/// @brief View-model carrying aggregate statistics displayed on the admin dashboard.
namespace BloodDonationSystem.Models
{
	/// <summary>
	/// Aggregate statistics computed from live database data and passed to the
	/// admin dashboard view by <c>DashboardController.Index</c>.
	/// </summary>
	public class DashboardStats
	{
		/// <summary>Total number of donors registered in the system.</summary>
		public int TotalDonors { get; set; }

		/// <summary>Number of donors whose <c>Availability</c> flag is currently <c>true</c>.</summary>
		public int AvailableDonors { get; set; }

		/// <summary>Number of emergency requests with status <c>"Pending"</c>.</summary>
		public int OpenRequests { get; set; }

		/// <summary>Total number of emergency requests across all statuses.</summary>
		public int TotalRequests { get; set; }
	}
}
