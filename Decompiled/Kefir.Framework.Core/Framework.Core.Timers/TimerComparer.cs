using System.Collections.Generic;
using Framework.Core.Timer;

namespace Framework.Core.Timers;

public class TimerComparer : Comparer<ITimerInfo>
{
	public override int Compare(ITimerInfo first, ITimerInfo second)
	{
		return 0;
	}
}
