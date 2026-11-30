using System.Collections;

namespace DevToDev.Analytics.Internal.Restrictions
{
	internal static class Validator
	{
		public static long? NumberOfCurrencies { get; set; }

		public static bool InInterval(string method, string argument, int value, int min, int max)
		{
			return false;
		}

		public static bool InInterval(string method, string argument, long value, long min, long max)
		{
			return false;
		}

		public static bool InInterval(string method, string argument, double value, double min, double max)
		{
			return false;
		}

		public static bool NotContainsNullTerminator(string method, string argument, string value)
		{
			return false;
		}

		public static bool NotNull<TValue>(string method, string argument, TValue value)
		{
			return false;
		}

		public static bool NotEmpty(string method, string argument, string value)
		{
			return false;
		}

		public static bool NotEmpty(string method, string argument, ICollection collection)
		{
			return false;
		}

		public static bool NotNullOrEmpty(string method, string argument, string value)
		{
			return false;
		}

		public static bool NotNullOrEmpty(string method, string argument, ICollection collection)
		{
			return false;
		}

		public static bool NotNullAndLengthIsEqual(string method, string argument, string value, long length)
		{
			return false;
		}
	}
}
