using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle
{
	public class UserChangeSectorStartOffsetIndexMessage : Message
	{
		private readonly IPrimitiveData<SectorDescription> _sector;

		private readonly IPrimitiveData<int> _startOffsetIndex;

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public int StartOffsetIndex
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public UserChangeSectorStartOffsetIndexMessage(SectorDescription sector, int startOffsetIndex)
		{
		}

		public UserChangeSectorStartOffsetIndexMessage()
		{
		}
	}
}
