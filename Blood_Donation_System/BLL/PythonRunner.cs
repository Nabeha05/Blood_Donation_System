using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace BloodDonationSystem.BLL
{
	public class PythonRunner
	{
		private readonly string _pythonExe;
		private readonly string _scriptPath;

		public PythonRunner(IConfiguration config)
		{
			_pythonExe = config["PythonSettings:PythonExe"];
			_scriptPath = config["PythonSettings:PythonScript"];
		}

		public string RunMatcher(string bloodGroup, string city)
		{
			var psi = new ProcessStartInfo
			{
				FileName = _pythonExe,
				Arguments = $"\"{_scriptPath}\" \"{bloodGroup}\" \"{city}\"",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};

			using (var p = Process.Start(psi))
			{
				string output = p.StandardOutput.ReadToEnd();
				p.WaitForExit();
				return output;
			}
		}
	}
}
namespace Blood_Donation_System.BLL
{
    public class PythonRunner
    {
    }
}
