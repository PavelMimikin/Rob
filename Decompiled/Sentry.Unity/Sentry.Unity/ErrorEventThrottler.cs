using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sentry.Unity;

internal class ErrorEventThrottler : IThrottler
{
	private readonly struct LruEntry(int hash, DateTimeOffset timestamp)
	{
		public readonly int Hash = 0;

		public readonly DateTimeOffset Timestamp = default;
	}

	private readonly Dictionary<int, LinkedListNode<LruEntry>> _cache;

	private readonly LinkedList<LruEntry> _accessOrder;

	private readonly object _lock;

	private readonly int _maxBufferSize;

	private readonly TimeSpan _dedupeWindow;

	public ErrorEventThrottler(TimeSpan dedupeWindow, int maxBufferSize = 100)
	{
	}

	public bool ShouldCaptureEvent(string message, string stackTrace, LogType logType)
	{
		return false;
	}

	public bool ShouldCaptureBreadcrumb(string message, LogType logType)
	{
		return false;
	}

	public bool ShouldCaptureStructuredLog(string message, LogType logType)
	{
		return false;
	}

	public bool ShouldCaptureException(Exception exception)
	{
		return false;
	}

	private bool ShouldCaptureByHash(int hash)
	{
		return false;
	}

	private static int ComputeExceptionHash(Exception exception)
	{
		return 0;
	}

	private static int ComputeHash(string message, string stackTrace)
	{
		return 0;
	}

	private static int ComputeStackTraceHash(string stackTrace, int maxLength)
	{
		return 0;
	}

	private void EvictOldest()
	{
	}
}
