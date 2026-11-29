using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Unity.Integrations;

namespace Sentry.Unity;

internal abstract class AnrWatchDog
{
	public const string Mechanism = "MainThreadWatchdog";

	protected readonly int DetectionTimeoutMs;

	protected readonly int SleepIntervalMs;

	protected readonly IDiagnosticLogger? Logger;

	protected readonly SentryMonoBehaviour MonoBehaviour;

	[CompilerGenerated]
	private EventHandler<ApplicationNotRespondingException> m_OnApplicationNotResponding;

	protected bool Paused { get; private set; }

	internal event EventHandler<ApplicationNotRespondingException> OnApplicationNotResponding
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	internal AnrWatchDog(IDiagnosticLogger? logger, SentryMonoBehaviour monoBehaviour, TimeSpan detectionTimeout)
	{
	}

	internal abstract void Stop(bool wait = false);

	protected void Report()
	{
	}
}
