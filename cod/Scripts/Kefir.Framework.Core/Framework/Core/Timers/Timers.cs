using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Framework.Core.Timer;

namespace Framework.Core.Timers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Timers : IUpdateTimers, ITimers
	{
		private readonly SortedSet<Framework.Core.Timer.Timer> _timers;

		private readonly INow _now;

		private int _index;

		public long Now
		{
			get
			{
				return 0L;
			}
		}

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
}
