using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle;

public class UserChangeSectorStartOffsetIndexMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector;

	private readonly IPrimitiveData<int> _startOffsetIndex;

	public SectorDescription Sector => null;

	public int StartOffsetIndex => 0;

	public override string Type => null;

	public UserChangeSectorStartOffsetIndexMessage(SectorDescription sector, int startOffsetIndex)
	{
	}

	public UserChangeSectorStartOffsetIndexMessage()
	{
	}
}
