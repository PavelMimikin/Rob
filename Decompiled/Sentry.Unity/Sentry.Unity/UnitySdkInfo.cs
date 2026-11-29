namespace Sentry.Unity;

internal static class UnitySdkInfo
{
	public const string Name = "sentry.dotnet.unity";

	public const string PackageName = "upm:sentry.unity";

	public static readonly SdkVersion Sdk;

	public static string Version { get; }
}
