using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class InstallationIdHelper
	{
		private readonly object _installationIdLock;

		[Nullable(2)]
		private string _installationId;

		public InstallationIdHelper(SentryOptions options)
		{
		}

		[NullableContext(2)]
		public string TryGetInstallationId()
		{
			return null;
		}

		[NullableContext(2)]
		private string TryGetPersistentInstallationId()
		{
			return null;
		}

		[NullableContext(2)]
		private string TryGetHardwareInstallationId()
		{
			return null;
		}

		internal static string GetMachineNameInstallationId()
		{
			return null;
		}
	}
}
