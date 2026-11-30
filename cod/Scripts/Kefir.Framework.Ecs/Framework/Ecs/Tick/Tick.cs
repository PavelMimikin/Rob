using System.Runtime.CompilerServices;

namespace Framework.Ecs.Tick
{
	public class Tick : ITick
	{
		private long _elapsedTime;

		private long _ts;

		private long _tickIndex;

		[CompilerGenerated]
		private readonly long _003CPeriod_003Ek__BackingField;

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public long TickIndex
		{
			get
			{
				return 0L;
			}
		}

		public long ElapsedTime
		{
			get
			{
				return 0L;
			}
		}

		public long Period
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriod_003Ek__BackingField;
			}
		}

		public Tick(long ts, long tickIndex, long period)
		{
		}

		public void Inc()
		{
		}
	}
}
