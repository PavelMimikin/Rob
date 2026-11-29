using System.Collections.Generic;
using Framework.Core.Now;
using Framework.Core.Timer;

namespace Framework.Core.Timers;

public class Timers : IUpdateTimers, ITimers
{
	private readonly SortedSet<Framework.Core.Timer.Timer> _timers;

	private readonly INow _now;

	private int _index;

	public long Now => 0L;

	public Timers(INow now)
	{
	}

	public ITimer StartTimer(long ts)
	{
		return null;
	}

	public void Update()
	{
	}

	public void Stop(Framework.Core.Timer.Timer timer)
	{
	}
}
