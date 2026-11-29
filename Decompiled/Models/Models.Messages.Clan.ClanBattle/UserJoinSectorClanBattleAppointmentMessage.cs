using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle;

public class UserJoinSectorClanBattleAppointmentMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector;

	public SectorDescription Sector => null;

	public override string Type => null;

	public UserJoinSectorClanBattleAppointmentMessage(SectorDescription sector)
	{
	}

	public UserJoinSectorClanBattleAppointmentMessage()
	{
	}
}
