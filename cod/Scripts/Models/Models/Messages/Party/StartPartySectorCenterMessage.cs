using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Party
{
	public class StartPartySectorCenterMessage : Message
	{
		private readonly IPrimitiveData<SectorDescription> _sector;

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public StartPartySectorCenterMessage(SectorDescription sector)
		{
		}

		public StartPartySectorCenterMessage()
		{
		}
	}
}
