using System.Collections;

namespace DevToDev.Core.Internal.Restrictions
{
	internal interface IValidator
	{
		long? NumberOfCurrencies { get; set; }

		bool InInterval(string method, string argument, int value, int min, int max);

		bool InInterval(string method, string argument, long value, long min, long max);

		bool InInterval(string method, string argument, double value, double min, double max);

		bool NotNull<TValue>(string method, string argument, TValue value);

		bool NotEmpty(string method, string argument, string value);

		bool NotEmpty(string method, string argument, ICollection collection);

		bool NotNullOrEmpty(string method, string argument, string value);

		bool NotNullOrEmpty(string method, string argument, ICollection collection);

		bool NotNullAndLengthIsEqual(string method, string argument, string value, long length);
	}
}
