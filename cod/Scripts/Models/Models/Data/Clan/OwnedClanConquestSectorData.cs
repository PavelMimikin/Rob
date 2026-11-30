using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Clan
{
	public class OwnedClanConquestSectorData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClanBattleStartOffsetIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCashReward_003Ek__BackingField;

		public IPrimitiveData<int> ClanBattleStartOffsetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleStartOffsetIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CashReward
		{
			[CompilerGenerated]
			get
			{
				return _003CCashReward_003Ek__BackingField;
			}
		}
	}
}
