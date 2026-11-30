using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle
{
	public class UserAddSectorBetMessage : Message
	{
		private readonly IPrimitiveData<SectorDescription> _sector;

		private readonly IPrimitiveData<int> _amount;

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public int Amount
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

		public UserAddSectorBetMessage(SectorDescription sector, int amount)
		{
		}

		public UserAddSectorBetMessage()
		{
		}
	}
}
