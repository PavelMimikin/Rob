using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	public class CashWithdrawalClientModel
	{
		public enum State
		{
			Open = 0,
			Close = 1
		}

		[CompilerGenerated]
		private readonly bool _003CIsNpc_003Ek__BackingField;

		public bool IsNpc
		{
			[CompilerGenerated]
			get
			{
				return _003CIsNpc_003Ek__BackingField;
			}
		}

		public State CurrentState { get; private set; }

		public CashWithdrawalClientModel(bool isNpc)
		{
		}

		public void SetState(State state)
		{
		}
	}
}
