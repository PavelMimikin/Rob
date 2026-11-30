using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetImprisonmentYearsMessage : Message
	{
		private readonly IPrimitiveData<int> _amount;

		public int Years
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

		public CheatSetImprisonmentYearsMessage(int amount)
		{
		}

		public CheatSetImprisonmentYearsMessage()
		{
		}
	}
}
