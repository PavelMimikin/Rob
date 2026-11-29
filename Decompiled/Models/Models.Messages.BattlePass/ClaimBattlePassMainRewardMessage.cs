using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Messages.BattlePass;

public class ClaimBattlePassMainRewardMessage : Message
{
	private readonly IPrimitiveData<BattlePassDescription> _battlePass;

	public BattlePassDescription BattlePass => null;

	public override string Type => null;

	public ClaimBattlePassMainRewardMessage(BattlePassDescription battlePass)
	{
	}

	public ClaimBattlePassMainRewardMessage()
	{
	}
}
