using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.FindRealmById
{
	public class FindRealmByIdMessage : Message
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

		public FindRealmByIdMessage(int realmId)
		{
		}

		public FindRealmByIdMessage()
		{
		}
	}
}
