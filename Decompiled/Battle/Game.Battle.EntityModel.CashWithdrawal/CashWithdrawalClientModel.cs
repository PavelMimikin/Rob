namespace Game.Battle.EntityModel.CashWithdrawal;

public class CashWithdrawalClientModel
{
	public enum State
	{
		Open,
		Close
	}

	public bool IsNpc { get; }

	public State CurrentState { get; private set; }

	public CashWithdrawalClientModel(bool isNpc)
	{
	}

	public void SetState(State state)
	{
	}
}
