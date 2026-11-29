using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Models.References.BattlePass;

namespace Models.Data.BattlePass;

public class BattlePassData : CompositeData
{
	public IPrimitiveData<bool> IsPremiumBought { get; }

	public IPrimitiveData<bool> IsMainRewardClaimed { get; }

	public SetData<int> ClaimedPremiumRewards { get; }

	public SetData<int> ClaimedFreeRewards { get; }

	public IPrimitiveData<int> ClaimedRepeatableRewardsCount { get; }

	public BattlePassData(BattlePassDescription battlePass)
	{
	}
}
