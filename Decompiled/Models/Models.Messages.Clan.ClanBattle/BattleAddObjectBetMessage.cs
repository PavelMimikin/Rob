using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle;

public class BattleAddObjectBetMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType;

	private readonly IPrimitiveData<int> _amount;

	public ClanConquestObjectTypeDescription ObjectType => null;

	public int Amount => 0;

	public override string Type => null;

	public BattleAddObjectBetMessage(ClanConquestObjectTypeDescription objectType, int amount)
	{
	}

	public BattleAddObjectBetMessage()
	{
	}
}
