using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetBankAccountMessage : Message
	{
		private readonly IPrimitiveData<bool> _bankAccount;

		public bool BankAccount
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

		public CheatSetBankAccountMessage(bool bankAccount)
		{
		}

		public CheatSetBankAccountMessage()
		{
		}
	}
}
