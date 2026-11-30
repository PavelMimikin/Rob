using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle
{
	public class BattleAddObjectBetMessage : Message
	{
		private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType;

		private readonly IPrimitiveData<int> _amount;

		public ClanConquestObjectTypeDescription ObjectType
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

		public BattleAddObjectBetMessage(ClanConquestObjectTypeDescription objectType, int amount)
		{
		}

		public BattleAddObjectBetMessage()
		{
		}
	}
}
