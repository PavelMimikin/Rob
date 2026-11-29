using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages;

public class FindSectorCenterMessage : Message
{
	private readonly IPrimitiveData<SectorDescription> _sector;

	public SectorDescription Sector => null;

	public override string Type => null;

	public FindSectorCenterMessage(SectorDescription sector)
	{
	}

	public FindSectorCenterMessage()
	{
	}
}
