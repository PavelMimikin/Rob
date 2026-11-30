using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HubExtensions
	{
		[NullableContext(0)]
		private sealed class LockedScope : IDisposable
		{
			[Nullable(1)]
			private readonly IDisposable _scope;

			[NullableContext(1)]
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

		public static ITransactionTracer StartTransaction(this IHub hub, string name, string operation, [Nullable(2)] string description)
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

		public static void AddBreadcrumb(this IHub hub, string message, [Nullable(2)] string category = null, [Nullable(2)] string type = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[NullableContext(2)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddBreadcrumb([Nullable(1)] this IHub hub, ISystemClock clock, [Nullable(1)] string message, string category = null, string type = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		public static void AddBreadcrumb(this IHub hub, Breadcrumb breadcrumb, [Nullable(2)] SentryHint hint = null)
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
			return default(SentryId);
		}

		public static SentryId CaptureException(this IHub hub, Exception ex, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		public static SentryId CaptureFeedback(this IHub hub, SentryFeedback feedback, Action<Scope> configureScope, [Nullable(2)] SentryHint hint = null)
		{
			return default(SentryId);
		}

		public static SentryId CaptureMessage(this IHub hub, string message, Action<Scope> configureScope, SentryLevel level = SentryLevel.Info)
		{
			return default(SentryId);
		}

		internal static ITransactionTracer StartTransaction(this IHub hub, ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext, [Nullable(2)] DynamicSamplingContext dynamicSamplingContext)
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
			traceId = default(SentryId);
			spanId = null;
		}
	}
}
