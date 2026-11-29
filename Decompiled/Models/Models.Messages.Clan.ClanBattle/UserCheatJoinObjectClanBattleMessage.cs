using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle;

public class UserCheatJoinObjectClanBattleMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType;

	private readonly IPrimitiveData<ClanBattleTeamDescription> _team;

	public ClanConquestObjectTypeDescription ObjectType => null;

	public ClanBattleTeamDescription Team => null;

	public override string Type => null;

	public UserCheatJoinObjectClanBattleMessage(ClanConquestObjectTypeDescription objectType, ClanBattleTeamDescription team)
	{
	}

	public UserCheatJoinObjectClanBattleMessage()
	{
	}
}
