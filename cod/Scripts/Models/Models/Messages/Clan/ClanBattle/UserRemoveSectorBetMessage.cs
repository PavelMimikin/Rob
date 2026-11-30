using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle
{
	public class UserRemoveSectorBetMessage : Message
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

		public UserRemoveSectorBetMessage(SectorDescription sector)
		{
		}

		public UserRemoveSectorBetMessage()
		{
		}
	}
}
