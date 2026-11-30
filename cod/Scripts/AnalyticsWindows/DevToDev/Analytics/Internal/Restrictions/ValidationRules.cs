using System;

namespace DevToDev.Analytics.Internal.Restrictions
{
	internal static class ValidationRules
	{
		private static void NotifyThatMethodExecutionWasCanceled(string method)
		{
		}

		public static void NotifyThatMethodHasError(string method, Exception e)
		{
		}

		public static string ValidateInitializationKey(string appKey)
		{
			return null;
		}

		private static void NotifyThatArgumentHasNullTerminator(string method, string argument)
		{
		}
	}
}
