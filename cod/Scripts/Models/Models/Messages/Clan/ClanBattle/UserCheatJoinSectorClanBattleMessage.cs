using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Messages.Clan.ClanBattle
{
	public class UserCheatJoinSectorClanBattleMessage : Message
	{
		private readonly IPrimitiveData<SectorDescription> _sector;

		private readonly IPrimitiveData<ClanBattleTeamDescription> _team;

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public ClanBattleTeamDescription Team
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

		public UserCheatJoinSectorClanBattleMessage(SectorDescription sector, ClanBattleTeamDescription team)
		{
		}

		public UserCheatJoinSectorClanBattleMessage()
		{
		}
	}
}
