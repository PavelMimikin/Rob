using System;

namespace DevToDev.Analytics.Internal.Resources
{
	internal static class ValidationLogs
	{
		private static string InMethodAnErrorHasOccurred(string method)
		{
			return null;
		}

		public static string InMethodAnErrorHasOccurredWithException(string method, Exception e)
		{
			return null;
		}

		public static string SdkIsAlreadyInitialized(string method)
		{
			return null;
		}

		public static string SdkIsNotInitializedYet(string method)
		{
			return null;
		}

		public static string AllEventsAreExcluded()
		{
			return null;
		}

		public static string EventWithCodeIsExcluded(string code)
		{
			return null;
		}

		public static string EventWithCodeAndArgumentIsExcluded<T>(string code, T argument)
		{
			return null;
		}

		public static string ValueOfReservedKeyMustBe<T>(string key, T value, string type)
		{
			return null;
		}

		public static string ValueOfReservedKeyMustBeInRange<T>(string key, string type, T min, T max)
		{
			return null;
		}

		public static string StringWasTruncatedTo(string method, string argument, string value, long max)
		{
			return null;
		}

		public static string ExecutionOfMethodWasCanceled(string method)
		{
			return null;
		}

		public static string ValuesIsLessThanMinPermittedValue<T>(string method, string argument, T value, T min)
		{
			return null;
		}

		public static string ValuesIsGreaterThanMaxPermittedValue<T>(string method, string argument, T value, T max)
		{
			return null;
		}

		public static string ArgumentIsNull(string method, string argument)
		{
			return null;
		}

		public static string ArgumentContainsNullTerminator(string method, string argument)
		{
			return null;
		}

		public static string ArgumentIsEmpty(string method, string argument)
		{
			return null;
		}

		public static string ArgumentMustBeOfValidType(string method, string argument, string type)
		{
			return null;
		}

		public static string ArgumentCannotBeNan(string method, string argument)
		{
			return null;
		}

		public static string ArgumentCannotBeInfinity(string method, string argument)
		{
			return null;
		}

		public static string ArgumentLengthMustBeEqualTo(string method, string argument, string value, long size)
		{
			return null;
		}

		public static string SessionIsAlreadyActive(string method)
		{
			return null;
		}

		public static string SessionIsAlreadyInactive(string method)
		{
			return null;
		}

		public static string TrackingIsNotAvailable(string method)
		{
			return null;
		}

		public static string SessionIsNotActive(string method)
		{
			return null;
		}

		public static string MethodRestrictedByBackend(string method)
		{
			return null;
		}

		public static string MethodRestrictedByBackend<T>(string method, T parameter)
		{
			return null;
		}

		public static string KeyRestricted(string method, string key)
		{
			return null;
		}

		public static string EventWithCodeAndKeyIsExcluded(string code, string key)
		{
			return null;
		}
	}
}
