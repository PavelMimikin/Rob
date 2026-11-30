using System.Runtime.CompilerServices;

namespace Sentry.PlatformAbstractions
{
	internal static class FrameworkInstallationExtensions
	{
		[NullableContext(2)]
		internal static string GetVersionNumber(this FrameworkInstallation frameworkInstall)
		{
			return null;
		}
	}
}
