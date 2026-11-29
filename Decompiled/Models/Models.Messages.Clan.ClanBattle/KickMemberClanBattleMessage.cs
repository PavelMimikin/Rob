using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan.ClanBattle;

public class KickMemberClanBattleMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	public int EntityId => 0;

	public override string Type => null;

	public KickMemberClanBattleMessage(int entityId)
	{
	}

	public KickMemberClanBattleMessage()
	{
	}
}
