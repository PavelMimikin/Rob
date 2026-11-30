using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class JoinRealmMessage : Message
	{
		private readonly IPrimitiveData<int> _realmId;

		public int RealmId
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

		public JoinRealmMessage(int realmId)
		{
		}

		public JoinRealmMessage()
		{
		}
	}
}
