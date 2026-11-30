using Framework.Replication.Data.Primitive;

namespace Models.Models.ReadyCheck
{
	public class BattleReadyCheckModel
	{
		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<int> _entityId;

		private readonly long _duration;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public BattleReadyCheckModel(IPrimitiveData<long> endTs, IPrimitiveData<int> entityId, long duration)
		{
		}

		public void Start(long now, int entityId = -1)
		{
		}

		public void Stop()
		{
		}

		private void Set(long ts, int entityId)
		{
		}
	}
}
