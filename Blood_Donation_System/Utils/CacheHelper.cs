using System;
using System.Collections.Generic;

namespace BloodDonationSystem.Utils
{
	public static class CacheHelper
	{
		private class CacheItem { public object Value; public DateTime Expiry; }
		private static readonly Dictionary<string, CacheItem> _store = new Dictionary<string, CacheItem>();
		private static readonly TimeSpan DefaultLife = TimeSpan.FromMinutes(2);

		public static T Get<T>(string key) where T : class
		{
			if (_store.TryGetValue(key, out var item) && item.Expiry > DateTime.Now)
				return item.Value as T;
			_store.Remove(key);
			return null;
		}

		public static void Set(string key, object value)
		{
			_store[key] = new CacheItem { Value = value, Expiry = DateTime.Now.Add(DefaultLife) };
		}
	}
}