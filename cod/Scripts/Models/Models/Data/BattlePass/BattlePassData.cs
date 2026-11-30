using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Models.References.BattlePass;

namespace Models.Data.BattlePass
{
	public class BattlePassData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsPremiumBought_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsMainRewardClaimed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<int> _003CClaimedPremiumRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<int> _003CClaimedFreeRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClaimedRepeatableRewardsCount_003Ek__BackingField;

		public IPrimitiveData<bool> IsPremiumBought
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPremiumBought_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsMainRewardClaimed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMainRewardClaimed_003Ek__BackingField;
			}
		}

		public SetData<int> ClaimedPremiumRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedPremiumRewards_003Ek__BackingField;
			}
		}

		public SetData<int> ClaimedFreeRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedFreeRewards_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClaimedRepeatableRewardsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedRepeatableRewardsCount_003Ek__BackingField;
			}
		}

		public BattlePassData(BattlePassDescription battlePass)
		{
		}
	}
}
