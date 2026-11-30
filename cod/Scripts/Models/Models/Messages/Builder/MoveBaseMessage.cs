using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Builder
{
	public class MoveBaseMessage : Message
	{
		private readonly IPrimitiveData<int> _spotIndex;

		public int SpotIndex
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

		public MoveBaseMessage(int spotIndex)
		{
		}

		public MoveBaseMessage()
		{
		}
	}
}
