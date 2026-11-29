using Sentry.Extensibility;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations;

internal class StartupTracingIntegration : ISdkIntegration
{
	private const string StartupTransactionOperation = "app.start";

	private const string StartupTransactionOrigin = "auto.app.start";

	private const string StartupSpanOrigin = "auto.app.start.unity";

	internal static ISpan? InitSpan;

	private const string InitSpanOperation = "runtime.init";

	internal static ISpan? SubSystemRegistrationSpan;

	private const string SubSystemSpanOperation = "runtime.init.subsystem";

	internal static ISpan? AfterAssembliesSpan;

	private const string AfterAssembliesSpanOperation = "runtime.init.afterassemblies";

	internal static ISpan? SplashScreenSpan;

	private const string SplashScreenSpanOperation = "runtime.init.splashscreen";

	internal static ISpan? FirstSceneLoadSpan;

	private const string FirstSceneLoadSpanOperation = "runtime.init.firstscene";

	internal static bool IsGameStartupFinished;

	internal static bool IsIntegrationRegistered;

	private static IDiagnosticLogger? Logger;

	internal static IApplication? Application;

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
