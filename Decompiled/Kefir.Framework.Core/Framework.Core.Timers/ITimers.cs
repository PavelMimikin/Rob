using Framework.Core.Timer;

namespace Framework.Core.Timers;

public interface ITimers
{
	long Now { get; }

	ITimer StartTimer(long ts);
}
