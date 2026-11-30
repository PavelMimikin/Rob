using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Unity.Integrations;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class AnrWatchDog
	{
		public const string Mechanism = "MainThreadWatchdog";

		protected readonly int DetectionTimeoutMs;

		protected readonly int SleepIntervalMs;

		[Nullable(2)]
		protected readonly IDiagnosticLogger Logger;

		protected readonly SentryMonoBehaviour MonoBehaviour;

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

		internal AnrWatchDog([Nullable(2)] IDiagnosticLogger logger, SentryMonoBehaviour monoBehaviour, TimeSpan detectionTimeout)
		{
		}

		internal abstract void Stop(bool wait = false);

		protected void Report()
		{
		}
	}
}
