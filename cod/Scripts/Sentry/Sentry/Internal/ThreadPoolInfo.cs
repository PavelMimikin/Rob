using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	internal sealed class ThreadPoolInfo : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly int _003CMinWorkerThreads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinCompletionPortThreads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxWorkerThreads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCompletionPortThreads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAvailableWorkerThreads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAvailableCompletionPortThreads_003Ek__BackingField;

		public int MinWorkerThreads
		{
			[CompilerGenerated]
			get
			{
				return _003CMinWorkerThreads_003Ek__BackingField;
			}
		}

		public int MinCompletionPortThreads
		{
			[CompilerGenerated]
			get
			{
				return _003CMinCompletionPortThreads_003Ek__BackingField;
			}
		}

		public int MaxWorkerThreads
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxWorkerThreads_003Ek__BackingField;
			}
		}

		public int MaxCompletionPortThreads
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCompletionPortThreads_003Ek__BackingField;
			}
		}

		public int AvailableWorkerThreads
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableWorkerThreads_003Ek__BackingField;
			}
		}

		public int AvailableCompletionPortThreads
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableCompletionPortThreads_003Ek__BackingField;
			}
		}

		public ThreadPoolInfo(int minWorkerThreads, int minCompletionPortThreads, int maxWorkerThreads, int maxCompletionPortThreads, int availableWorkerThreads, int availableCompletionPortThreads)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
