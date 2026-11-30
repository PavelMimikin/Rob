using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class ClaimImprisonmentAwardMessage : Message
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<int> _index;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public int Index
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

		public ClaimImprisonmentAwardMessage(int entityId, int index)
		{
		}

		public ClaimImprisonmentAwardMessage()
		{
		}
	}
}
