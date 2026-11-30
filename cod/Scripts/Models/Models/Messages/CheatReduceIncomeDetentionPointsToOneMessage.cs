using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatReduceIncomeDetentionPointsToOneMessage : Message
	{
		private readonly IPrimitiveData<bool> _value;

		public bool Value
		{
			get
			{
				return false;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatReduceIncomeDetentionPointsToOneMessage(bool value)
		{
		}

		public CheatReduceIncomeDetentionPointsToOneMessage()
		{
		}
	}
}
