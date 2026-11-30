using System.Runtime.CompilerServices;
using Sentry.Protocol;
using Sentry.Unity.Integrations;
using Sentry.Unity.Protocol;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class UnityScopeUpdater
	{
		private readonly SentryUnityOptions _options;

		private readonly IApplication _application;

		public UnityScopeUpdater(SentryUnityOptions options, IApplication application)
		{
		}

		public void ConfigureScope(Scope scope)
		{
		}

		private static void PopulateSdk(SdkVersion sdk)
		{
		}

		private void PopulateApp(App app)
		{
		}

		private void PopulateOperatingSystem(OperatingSystem operatingSystemContext)
		{
		}

		private void PopulateDevice(Device device)
		{
		}

		private void PopulateGpu(Gpu gpu)
		{
		}

		private void PopulateUnity(Sentry.Unity.Protocol.Unity unity)
		{
		}

		private void PopulateUser(Scope scope)
		{
		}
	}
}
