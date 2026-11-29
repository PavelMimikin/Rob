using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle;

public class UserJoinObjectClanBattleAppointmentMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _object;

	public ClanConquestObjectTypeDescription Object => null;

	public override string Type => null;

	public UserJoinObjectClanBattleAppointmentMessage(ClanConquestObjectTypeDescription @object)
	{
	}

	public UserJoinObjectClanBattleAppointmentMessage()
	{
	}
}
