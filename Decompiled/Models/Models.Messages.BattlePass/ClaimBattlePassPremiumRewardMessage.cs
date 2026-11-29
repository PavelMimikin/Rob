using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Messages.BattlePass;

public class ClaimBattlePassPremiumRewardMessage : Message
{
	private readonly IPrimitiveData<BattlePassDescription> _battlePass;

	private readonly IPrimitiveData<int> _rewardIndex;

	public BattlePassDescription BattlePass => null;

	public int RewardIndex => 0;

	public override string Type => null;

	public ClaimBattlePassPremiumRewardMessage(BattlePassDescription battlePass, int rewardIndex)
	{
	}

	public ClaimBattlePassPremiumRewardMessage()
	{
	}
}
