using System;
using DevToDev.Analytics.Platform;

namespace DevToDev.Analytics
{
	internal class UserCardProxy : IPlatformUserCard
	{
		private IPlatformUserCard platformUserCard;

		private IPlatformUserCard PlatformUserCard
		{
			get
			{
				return null;
			}
		}

		public void SetTester(bool value)
		{
		}

		public void SetCheater(bool value)
		{
		}

		public void Get(string key, Action<object> onGet)
		{
		}

		public void Set(string key, bool value)
		{
		}

		public void Set(string key, long value)
		{
		}

		public void Set(string key, double value)
		{
		}

		public void Set(string key, string value)
		{
		}

		public void Unset(params string[] keys)
		{
		}

		public void Increment(string key, long value)
		{
		}

		public void Increment(string key, double value)
		{
		}

		public void ClearUser()
		{
		}
	}
}
