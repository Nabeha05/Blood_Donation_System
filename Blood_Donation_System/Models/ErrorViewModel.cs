/// @file ErrorViewModel.cs
/// @brief View-model for the generic error page rendered by HomeController.
namespace Blood_Donation_System.Models
{
	/// <summary>
	/// View-model passed to the <c>/Home/Error</c> view.
	/// Exposes the current HTTP activity ID so developers can correlate
	/// requests in logs while keeping it hidden from end users.
	/// </summary>
	public class ErrorViewModel
	{
		/// <summary>
		/// Current ASP.NET Core activity / trace identifier.
		/// Sourced from <c>Activity.Current?.Id</c> or <c>HttpContext.TraceIdentifier</c>.
		/// </summary>
		public string? RequestId { get; set; }

		/// <summary>
		/// Returns <c>true</c> when <see cref="RequestId"/> is non-empty and should
		/// be rendered in the error view for diagnostic purposes.
		/// </summary>
		public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
	}
}
