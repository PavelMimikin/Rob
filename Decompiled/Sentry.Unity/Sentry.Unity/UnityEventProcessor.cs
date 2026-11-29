using Sentry.Extensibility;
using Sentry.Protocol;
using Sentry.Unity.Integrations;
using Sentry.Unity.Protocol;

namespace Sentry.Unity;

internal class UnityEventProcessor : ISentryEventProcessor, ISentryTransactionProcessor
{
	private readonly SentryUnityOptions _sentryOptions;

	private readonly ISentryUnityInfo _unityInfo;

	private readonly ISceneManager _sceneManager;

	private readonly IApplication _application;

	public UnityEventProcessor(SentryUnityOptions sentryOptions, ISentryUnityInfo unityInfo, IApplication? application = null, ISceneManager? sceneManager = null)
	{
	}

	public SentryTransaction Process(SentryTransaction transaction)
	{
		return null;
	}

	public SentryEvent Process(SentryEvent @event)
	{
		return null;
	}

	private void SetEventContext(IEventLike sentryEvent)
	{
	}

	private void PopulateApp(App app)
	{
	}

	private void PopulateDevice(Device device)
	{
	}

	private void PopulateUnity(Sentry.Unity.Protocol.Unity unity)
	{
	}

	private void PopulateSdkIntegrations(SdkVersion sdkVersion)
	{
	}
}
