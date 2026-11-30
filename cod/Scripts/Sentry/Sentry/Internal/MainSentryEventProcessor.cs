using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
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

		[CompilerGenerated]
		private readonly Func<ISentryStackTraceFactory> _003CSentryStackTraceFactoryAccessor_003Ek__BackingField;

		internal Func<ISentryStackTraceFactory> SentryStackTraceFactoryAccessor
		{
			[CompilerGenerated]
			get
			{
				return _003CSentryStackTraceFactoryAccessor_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		internal string Release
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		internal string Distribution
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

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
}
