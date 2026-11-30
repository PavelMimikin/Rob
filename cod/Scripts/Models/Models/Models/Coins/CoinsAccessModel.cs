using Framework.Replication.Data.Primitive;

namespace Models.Models.Coins
{
	public class CoinsAccessModel
	{
		private readonly IPrimitiveData<bool> _bankAccount;

		public bool HasAccess
		{
			get
			{
				return false;
			}
		}

		public bool HasBankAccount
		{
			get
			{
				return false;
			}
		}

		public CoinsAccessModel(IPrimitiveData<bool> bankAccount)
		{
		}

		public void AddBankAccount()
		{
		}

		public void RemoveAccount()
		{
		}

		public void Clear()
		{
		}
	}
}
