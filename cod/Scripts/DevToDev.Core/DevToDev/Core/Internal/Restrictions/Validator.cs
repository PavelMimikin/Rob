using System.Collections;

namespace DevToDev.Core.Internal.Restrictions
{
	internal class Validator : IValidator
	{
		public long? NumberOfCurrencies { get; set; }

		public bool InInterval(string method, string argument, int value, int min, int max)
		{
			return false;
		}

		public bool InInterval(string method, string argument, long value, long min, long max)
		{
			return false;
		}

		public bool InInterval(string method, string argument, double value, double min, double max)
		{
			return false;
		}

		public bool NotNull<TValue>(string method, string argument, TValue value)
		{
			return false;
		}

		public bool NotEmpty(string method, string argument, string value)
		{
			return false;
		}

		public bool NotEmpty(string method, string argument, ICollection collection)
		{
			return false;
		}

		public bool NotNullOrEmpty(string method, string argument, string value)
		{
			return false;
		}

		public bool NotNullOrEmpty(string method, string argument, ICollection collection)
		{
			return false;
		}

		public bool NotNullAndLengthIsEqual(string method, string argument, string value, long length)
		{
			return false;
		}
	}
}
