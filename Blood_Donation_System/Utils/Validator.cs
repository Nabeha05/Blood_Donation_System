using System;
using System.Text.RegularExpressions;

namespace BloodDonationSystem.Utils
{
	public static class Validator
	{
		private static readonly string[] ValidBloodGroups =
			{ "A+","A-","B+","B-","AB+","AB-","O+","O-" };

		public static bool IsValidAge(int age) => age >= 18 && age <= 65;
		public static bool IsValidBloodGroup(string bg) =>
			!string.IsNullOrWhiteSpace(bg) && Array.IndexOf(ValidBloodGroups, bg) >= 0;
		public static bool IsValidPhone(string phone) =>
			!string.IsNullOrWhiteSpace(phone) && Regex.IsMatch(phone, @"^03[0-9]{9}$");
		public static bool IsNotEmpty(string s) => !string.IsNullOrWhiteSpace(s);

		public static void AssertDonor(string name, int age, string bg, string city, string phone)
		{
			if (!IsNotEmpty(name)) throw new ArgumentException("Name is required");
			if (!IsValidAge(age)) throw new ArgumentException("Age must be 18-65");
			if (!IsValidBloodGroup(bg)) throw new ArgumentException("Invalid blood group");
			if (!IsNotEmpty(city)) throw new ArgumentException("City is required");
			if (!IsValidPhone(phone)) throw new ArgumentException("Phone must be 03XXXXXXXXX");
		}
	}
}
namespace Blood_Donation_System.Utils
{
    public class Validator
    {
    }
}
