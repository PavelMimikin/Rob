using Framework.Replication.Data.Primitive;

namespace Models.Models.BuildingResetTime
{
	public class BuildingResetTimeModel
	{
		private readonly IPrimitiveData<long> _ts;

		private readonly IPrimitiveData<int> _resetEmptyAttempts;

		private readonly long _time;

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public bool IsStarted
		{
			get
			{
				return false;
			}
		}

		public bool IsMaxResetEmptyAttempts
		{
			get
			{
				return false;
			}
		}

		public BuildingResetTimeModel(IPrimitiveData<long> ts, IPrimitiveData<int> resetEmptyAttempts, long time)
		{
		}

		public void Start(long now)
		{
		}

		public void Prolong()
		{
		}

		public void Stop()
		{
		}
	}
}
