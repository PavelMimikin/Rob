using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle
{
	public class CheatAddClanConquestSectorOwnerMessage : Message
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

		public CheatAddClanConquestSectorOwnerMessage(SectorDescription sector)
		{
		}

		public CheatAddClanConquestSectorOwnerMessage()
		{
		}
	}
}
