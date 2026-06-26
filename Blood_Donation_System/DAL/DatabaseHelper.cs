/// @file DatabaseHelper.cs
/// @brief Low-level SQL Server wrapper used by all repository classes.
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BloodDonationSystem.DAL
{
	/// <summary>
	/// Provides a thin, reusable wrapper around <see cref="SqlConnection"/> and
	/// <see cref="SqlCommand"/>. Registered as a singleton so the connection string
	/// is read from configuration only once.
	/// </summary>
	public class DatabaseHelper
	{
		/// <summary>ADO.NET connection string loaded from <c>appsettings.json</c> key <c>ConnectionStrings:BloodDB</c>.</summary>
		private readonly string _connString;

		/// <summary>
		/// Initializes the helper by reading the <c>BloodDB</c> connection string.
		/// </summary>
		/// <param name="config">Application configuration injected by the DI container.</param>
		public DatabaseHelper(IConfiguration config)
		{
			_connString = config.GetConnectionString("BloodDB");
		}

		/// <summary>
		/// Executes a SELECT query and returns the result as a <see cref="DataTable"/>.
		/// Opens and closes the connection within the call.
		/// </summary>
		/// <param name="sql">Parameterized SQL SELECT statement.</param>
		/// <param name="parameters">Optional array of <see cref="SqlParameter"/> values to bind.</param>
		/// <returns>A <see cref="DataTable"/> containing all rows returned by the query.</returns>
		public DataTable ExecuteSelect(string sql, SqlParameter[] parameters = null)
		{
			using (var con = new SqlConnection(_connString))
			using (var cmd = new SqlCommand(sql, con))
			{
				if (parameters != null) cmd.Parameters.AddRange(parameters);
				con.Open();
				var dt = new DataTable();
				using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
				return dt;
			}
		}

		/// <summary>
		/// Executes an INSERT, UPDATE, or DELETE statement.
		/// Opens and closes the connection within the call.
		/// </summary>
		/// <param name="sql">Parameterized SQL DML statement.</param>
		/// <param name="parameters">Optional array of <see cref="SqlParameter"/> values to bind.</param>
		/// <returns>Number of rows affected by the statement.</returns>
		public int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
		{
			using (var con = new SqlConnection(_connString))
			using (var cmd = new SqlCommand(sql, con))
			{
				if (parameters != null) cmd.Parameters.AddRange(parameters);
				con.Open();
				return cmd.ExecuteNonQuery();
			}
		}
	}
}
