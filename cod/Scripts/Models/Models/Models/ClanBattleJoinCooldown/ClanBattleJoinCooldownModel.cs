using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanBattleJoinCooldown
{
	public class ClanBattleJoinCooldownModel
	{
		private readonly IPrimitiveData<long> _data;

		private long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public ClanBattleJoinCooldownModel(IPrimitiveData<long> data)
		{
		}

		public bool IsActive(long now)
		{
			return false;
		}

		public void Set(long ts)
		{
		}
	}
}
