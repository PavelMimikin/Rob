using System;
using System.Collections.Generic;
using System.Globalization;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal class MainSentryEventProcessor : ISentryEventProcessor
{
	internal const string CultureInfoKey = "Current Culture";

	internal const string CurrentUiCultureKey = "Current UI Culture";

	internal const string MemoryInfoKey = "Memory Info";

	internal const string ThreadPoolInfoKey = "ThreadPool Info";

	internal const string IsDynamicCodeKey = "Dynamic Code";

	internal const string IsDynamicCodeCompiledKey = "Compiled";

	internal const string IsDynamicCodeSupportedKey = "Supported";

	private readonly Enricher _enricher;

	private readonly SentryOptions _options;

	internal Func<ISentryStackTraceFactory> SentryStackTraceFactoryAccessor { get; }

	internal string? Release => null;

	internal string? Distribution => null;

	public MainSentryEventProcessor(SentryOptions options, Func<ISentryStackTraceFactory> sentryStackTraceFactoryAccessor)
	{
	}

	public SentryEvent Process(SentryEvent @event)
	{
		return null;
	}

	private static void AddMemoryInfo(SentryContexts contexts)
	{
	}

	private static void AddThreadPoolInfo(SentryContexts contexts)
	{
	}

	private static IDictionary<string, string> CultureInfoToDictionary(CultureInfo cultureInfo)
	{
		return null;
	}
}
