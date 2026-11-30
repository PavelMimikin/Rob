using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	internal interface IApplication
	{
		string ActiveSceneName { get; }

		bool IsEditor { get; }

		string ProductName { get; }

		string Version { get; }

		string BuildGUID { get; }

		string UnityVersion { get; }

		string PersistentDataPath { get; }

		RuntimePlatform Platform { get; }

		event LogCallback LogMessageReceived;

		event Action LowMemory;

		event Action Quitting;
	}
}
