using System;
using UnityEngine;

namespace Sentry.Unity
{
	[Serializable]
	public class ExperimentalSentryUnityOptions
	{
		[field: SerializeField]
		public MacosBackend MacosBackend { get; set; }

		[field: SerializeField]
		public WindowsBackend WindowsBackend { get; set; }

		[field: SerializeField]
		public LinuxBackend LinuxBackend { get; set; }

		[field: SerializeField]
		public bool EnableNativeAppHangTracking { get; set; }
	}
}
