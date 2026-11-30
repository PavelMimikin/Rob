using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class StartupTracingIntegration : ISdkIntegration
	{
		private const string StartupTransactionOperation = "app.start";

		private const string StartupTransactionOrigin = "auto.app.start";

		private const string StartupSpanOrigin = "auto.app.start.unity";

		[Nullable(2)]
		internal static ISpan InitSpan;

		private const string InitSpanOperation = "runtime.init";

		[Nullable(2)]
		internal static ISpan SubSystemRegistrationSpan;

		private const string SubSystemSpanOperation = "runtime.init.subsystem";

		[Nullable(2)]
		internal static ISpan AfterAssembliesSpan;

		private const string AfterAssembliesSpanOperation = "runtime.init.afterassemblies";

		[Nullable(2)]
		internal static ISpan SplashScreenSpan;

		private const string SplashScreenSpanOperation = "runtime.init.splashscreen";

		[Nullable(2)]
		internal static ISpan FirstSceneLoadSpan;

		private const string FirstSceneLoadSpanOperation = "runtime.init.firstscene";

		internal static bool IsGameStartupFinished;

		internal static bool IsIntegrationRegistered;

		[Nullable(2)]
		private static IDiagnosticLogger Logger;

		[Nullable(2)]
		internal static IApplication Application;

		public void Register(IHub hub, SentryOptions sentryOptions)
		{
		}

		internal static bool IsStartupTracingAllowed()
		{
			return false;
		}

		public static void StartTracing()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		public static void AfterAssembliesLoaded()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		public static void BeforeSplashScreen()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		public static void BeforeSceneLoad()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		public static void AfterSceneLoad()
		{
		}
	}
}
