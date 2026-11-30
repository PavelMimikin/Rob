using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle
{
	public class UserCheatJoinObjectClanBattleMessage : Message
	{
		private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType;

		private readonly IPrimitiveData<ClanBattleTeamDescription> _team;

		public ClanConquestObjectTypeDescription ObjectType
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

		public UserCheatJoinObjectClanBattleMessage(ClanConquestObjectTypeDescription objectType, ClanBattleTeamDescription team)
		{
		}

		public UserCheatJoinObjectClanBattleMessage()
		{
		}
	}
}
