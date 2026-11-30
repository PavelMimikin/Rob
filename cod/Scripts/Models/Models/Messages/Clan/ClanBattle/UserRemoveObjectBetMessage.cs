using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Messages.Clan.ClanBattle
{
	public class UserRemoveObjectBetMessage : Message
	{
		private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _object;

		public ClanConquestObjectTypeDescription Object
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

		public UserRemoveObjectBetMessage(ClanConquestObjectTypeDescription @object)
		{
		}

		public UserRemoveObjectBetMessage()
		{
		}
	}
}
