namespace DevToDev.Core.Internal.Backends
{
	internal static class Api
	{
		public static class Certificate
		{
			public const string DOMAIN = "https://go.microsoft.com";

			public const string FWLINK_PATH_SEGMENT = "fwlink";

			public const string LINK_ID_QUERY_PARAMETER_KEY = "LinkId";

			public const string LINK_ID_QUERY_PARAMETER_VALUE = "246509";

			public const string CERTIFICATE_ID_QUERY_PARAMETER_KEY = "cid";
		}

		public static class ReceiptValidation
		{
			public const string ENDPOINT = "verify/payment";

			public const string PARAMETER_APP_ID = "appId";
		}

		public static class ABTests
		{
			public const string CONFIG_ENDPOINT = "remoteconfig/get";

			public const string OFFER_ENDPOINT = "remoteconfig/offer";
		}

		public const string PRIMARY_HOST = "https://statgw.devtodev.com";

		public const string API_VERSION = "v2";

		public const string ANALYTICS_PATH_SEGMENT = "analytics";

		public const string CONFIG_PATH_SEGMENT = "config";

		public const string REPORT_PATH_SEGMENT = "report";

		public const string IDENTIFICATION_PATH_SEGMENT = "identification";

		public const string APP_ID_QUERY_PARAMETER = "appId";

		public static string DebugUrlRoot { get; set; }

		public static string DebugUrlSegment { get; set; }

		public static string[] FallbackProxyUrls { get; set; }
	}
}
