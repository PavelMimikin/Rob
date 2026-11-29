using System;
using System.Collections.Generic;
using System.ComponentModel;
using Sentry.Infrastructure;

namespace Sentry;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HubExtensions
{
	private sealed class LockedScope : IDisposable
	{
		private readonly IDisposable _scope;

		public LockedScope(IHub hub)
		{
		}

		public void Dispose()
		{
		}
	}

	public static ITransactionTracer StartTransaction(this IHub hub, ITransactionContext context)
	{
		return null;
	}

	public static ITransactionTracer StartTransaction(this IHub hub, string name, string operation)
	{
		return null;
	}

	public static ITransactionTracer StartTransaction(this IHub hub, string name, string operation, string? description)
	{
		return null;
	}

	public static ITransactionTracer StartTransaction(this IHub hub, string name, string operation, SentryTraceHeader traceHeader)
	{
		return null;
	}

	public static ISpan StartSpan(this IHub hub, string operation, string description)
	{
		return null;
	}

	public static void AddBreadcrumb(this IHub hub, string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void AddBreadcrumb(this IHub hub, ISystemClock? clock, string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	public static void AddBreadcrumb(this IHub hub, Breadcrumb breadcrumb, SentryHint? hint = null)
	{
	}

	public static IDisposable PushAndLockScope(this IHub hub)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void LockScope(this IHub hub)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void UnlockScope(this IHub hub)
	{
	}

	internal static SentryId CaptureExceptionInternal(this IHub hub, Exception ex)
	{
		return default;
	}

	public static SentryId CaptureException(this IHub hub, Exception ex, Action<Scope> configureScope)
	{
		return default;
	}

	public static SentryId CaptureFeedback(this IHub hub, SentryFeedback feedback, Action<Scope> configureScope, SentryHint? hint = null)
	{
		return default;
	}

	public static SentryId CaptureMessage(this IHub hub, string message, Action<Scope> configureScope, SentryLevel level = SentryLevel.Info)
	{
		return default;
	}

	internal static ITransactionTracer StartTransaction(this IHub hub, ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext, DynamicSamplingContext? dynamicSamplingContext)
	{
		return null;
	}

	internal static ITransactionTracer GetTransaction(this IHub hub)
	{
		return null;
	}

	internal static ITransactionTracer GetTransactionIfSampled(this IHub hub)
	{
		return null;
	}

	internal static Scope GetScope(this IHub hub)
	{
		return null;
	}

	internal static void GetTraceIdAndSpanId(this IHub hub, out SentryId traceId, out SpanId? spanId)
	{
		traceId = default;
		spanId = null;
	}
}
