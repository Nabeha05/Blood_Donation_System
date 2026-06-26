using BloodDonationSystem.Models;
using System.Data.SqlClient;

namespace BloodDonationSystem.DAL
{
	public class UserRepository
	{
		private readonly DatabaseHelper _db;
		public UserRepository(DatabaseHelper db) { _db = db; }

		public User ValidateLogin(string username, string password)
		{
			string sql = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
			var pars = new[]
			{
				new SqlParameter("@u", username),
				new SqlParameter("@p", password)
			};
			var dt = _db.ExecuteSelect(sql, pars);
			if (dt.Rows.Count == 0) return null;

			var r = dt.Rows[0];
			return new User
			{
				UserID = (int)r["UserID"],
				Username = r["Username"].ToString(),
				Role = r["Role"].ToString(),
				LinkedID = r["LinkedID"] == DBNull.Value ? (int?)null : (int)r["LinkedID"]
			};
		}
	}
}