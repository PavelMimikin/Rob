using System;

namespace DevToDev.Core.External.Resources
{
	internal static class ErrorLogs
	{
		public static string CantParseResponseData(string error)
		{
			return null;
		}

		public static string CantCreateConfigRequest(string description)
		{
			return null;
		}

		public static string CantCreateReportRequest(string description)
		{
			return null;
		}

		public static string CantParseVerificationData()
		{
			return null;
		}

		public static string CantEncodeHeaderIntoBase64String(string value)
		{
			return null;
		}

		public static string TypeDoesNotMatchInIncrement<T1, T2>(T1 savedValue, T2 incrementValue)
		{
			return null;
		}

		public static string OverflowInIncrement(string key)
		{
			return null;
		}

		public static string ReportSubmissionFailed(string uuid, int statusCode, string statusCodeDescription)
		{
			return null;
		}

		public static string CannotObtainDeviceInformation()
		{
			return null;
		}

		public static string CurrencyAccrualsResourceIsOverflowed(string name)
		{
			return null;
		}

		public static string LevelUpResourceIsOverflowed(string name)
		{
			return null;
		}

		public static string CustomEventParametersLimitIsReached(long count)
		{
			return null;
		}

		public static string JsonPropertyCannotBeReceived(string json, string property, Type type)
		{
			return null;
		}

		public static string JsonCannotBeParsed(string place, string json)
		{
			return null;
		}

		public static string KeyCannotBeNull()
		{
			return null;
		}

		public static string KeyCannotBeEmpty()
		{
			return null;
		}

		public static string ABTestsDefaultParametersIsEmpty()
		{
			return null;
		}

		public static string ABTestsRemoteValueCastError(string key)
		{
			return null;
		}
	}
}
