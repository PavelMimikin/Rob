using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Messages.BattlePass;

public class BuyBattlePassPremiumMessage : Message
{
	private readonly IPrimitiveData<BattlePassDescription> _battlePass;

	public BattlePassDescription BattlePass => null;

	public override string Type => null;

	public BuyBattlePassPremiumMessage(BattlePassDescription battlePass)
	{
	}

	public BuyBattlePassPremiumMessage()
	{
	}
}
