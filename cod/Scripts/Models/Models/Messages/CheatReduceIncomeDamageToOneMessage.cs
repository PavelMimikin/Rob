using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatReduceIncomeDamageToOneMessage : Message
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

		public CheatReduceIncomeDamageToOneMessage(bool value)
		{
		}

		public CheatReduceIncomeDamageToOneMessage()
		{
		}
	}
}
