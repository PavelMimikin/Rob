using Framework.Replication.Data.Primitive;

namespace Game.Global.Debt
{
	public class DebtPaidByClientModel
	{
		private readonly IPrimitiveData<bool> _isDebtPaidData;

		public bool Value
		{
			get
			{
				return false;
			}
		}

		public DebtPaidByClientModel(IPrimitiveData<bool> isDebtPaidData)
		{
		}
	}
}
