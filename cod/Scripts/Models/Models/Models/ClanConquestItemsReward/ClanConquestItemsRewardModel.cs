using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanConquestItemsReward
{
	public class ClanConquestItemsRewardModel
	{
		private static readonly long _noValue;

		private readonly IPrimitiveData<long> _data;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long CooldownStartTs
		{
			get
			{
				return 0L;
			}
		}

		public long CooldownEndTs
		{
			get
			{
				return 0L;
			}
		}

		public ClanConquestItemsRewardModel(IPrimitiveData<long> data)
		{
		}

		public void SetCooldownStartTs(long startTs)
		{
		}

		public void Deactivate()
		{
		}
	}
}
