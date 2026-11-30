using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	public interface IThrottler
	{
		bool ShouldCaptureEvent(string message, string stackTrace, LogType logType);

		bool ShouldCaptureBreadcrumb(string message, LogType logType);

		bool ShouldCaptureStructuredLog(string message, LogType logType);

		bool ShouldCaptureException(Exception exception);
	}
}
