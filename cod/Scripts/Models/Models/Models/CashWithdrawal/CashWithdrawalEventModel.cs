using Framework.Replication.Data.Primitive;

namespace Models.Models.CashWithdrawal
{
	public class CashWithdrawalEventModel
	{
		private readonly IPrimitiveData<bool> _data;

		private long _tickIndex;

		public bool Value
		{
			get
			{
				return false;
			}
		}

		public CashWithdrawalEventModel(IPrimitiveData<bool> data)
		{
		}

		public void Toggle(long tickIndex)
		{
		}
	}
}
