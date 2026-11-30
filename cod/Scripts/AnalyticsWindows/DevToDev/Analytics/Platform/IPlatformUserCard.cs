using System;

namespace DevToDev.Analytics.Platform
{
	internal interface IPlatformUserCard
	{
		void SetTester(bool value);

		void SetCheater(bool value);

		void Get(string key, Action<object> onGet);

		void Set(string key, bool value);

		void Set(string key, long value);

		void Set(string key, double value);

		void Set(string key, string value);

		void Unset(string[] keys);

		void Increment(string key, long value);

		void Increment(string key, double value);

		void ClearUser();
	}
}
