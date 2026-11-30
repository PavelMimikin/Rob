using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Timers;
using Framework.Core.Unit;

namespace Framework.Core.Timer
{
	public class Timer : Awaiter<Framework.Core.Unit.Unit>, ITimer, IAwaiter<Framework.Core.Unit.Unit>, INotifyCompletion, ITimerInfo
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		private readonly Framework.Core.Timers.Timers _timers;

		[CompilerGenerated]
		private readonly long _003CTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		public long Time
		{
			[CompilerGenerated]
			get
			{
				return _003CTime_003Ek__BackingField;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public Timer(Framework.Core.Timers.Timers timers, long time, int index)
		{
		}

		public void Stop()
		{
		}
	}
}
