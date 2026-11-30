using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Constants
	{
		public const string DsnEnvironmentVariable = "SENTRY_DSN";

		public const string ReleaseEnvironmentVariable = "SENTRY_RELEASE";

		public const string EnvironmentEnvironmentVariable = "SENTRY_ENVIRONMENT";

		public const string ProductionEnvironmentSetting = "production";

		public const string StagingEnvironmentSetting = "staging";

		public const string DevelopmentEnvironmentSetting = "development";

		public const string DebugEnvironmentSetting = "debug";

		public const string SdkName = "sentry.dotnet";
	}
}
