using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Builder
{
	public class SwapBuilderMessage : Message
	{
		private readonly IPrimitiveData<int> _firstSlotEntityId;

		private readonly IPrimitiveData<int> _secondSlotEntityId;

		public int FirstSlotEntityId
		{
			get
			{
				return 0;
			}
		}

		public int SecondSlotEntityId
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

		public SwapBuilderMessage(int firstSlotEntityId, int secondSlotEntityId)
		{
		}

		public SwapBuilderMessage()
		{
		}
	}
}
