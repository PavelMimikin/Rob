using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Timers;
using Framework.Core.Unit;

namespace Framework.Core.Timer;

public class Timer : Awaiter<Framework.Core.Unit.Unit>, ITimer, IAwaiter<Framework.Core.Unit.Unit>, INotifyCompletion, ITimerInfo
{
	private readonly Framework.Core.Timers.Timers _timers;

	public long Time { get; }

	public int Index { get; }

	public Timer(Framework.Core.Timers.Timers timers, long time, int index)
	{
	}

	public void Stop()
	{
	}
}
