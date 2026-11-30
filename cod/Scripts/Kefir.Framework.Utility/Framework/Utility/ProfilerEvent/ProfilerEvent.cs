using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.Utility.ProfilerConsumer;

namespace Framework.Utility.ProfilerEvent
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ProfilerEvent : IProfilerEvent, IDisposable
	{
		private readonly IProfilerConsumer _consumer;

		private readonly Stopwatch _stopwatch;

		[CompilerGenerated]
		private readonly string _003CSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CLabel_003Ek__BackingField;

		public string Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return _003CLabel_003Ek__BackingField;
			}
		}

		public double ElapsedMilliseconds
		{
			get
			{
				return 0.0;
			}
		}

		public ProfilerEvent(IProfilerConsumer consumer, string source, string label)
		{
		}

		public void Dispose()
		{
		}
	}
}
