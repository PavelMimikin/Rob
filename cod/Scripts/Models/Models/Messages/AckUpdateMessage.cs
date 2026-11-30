using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class AckUpdateMessage : Message
	{
		private readonly IPrimitiveData<long> _worldStateIndex;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public long WorldStateIndex
		{
			get
			{
				return 0L;
			}
		}

		public void SetIndex(long index)
		{
		}
	}
}
