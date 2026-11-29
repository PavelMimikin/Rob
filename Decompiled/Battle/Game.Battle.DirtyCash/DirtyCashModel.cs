namespace Game.Battle.DirtyCash;

public class DirtyCashModel
{
	private int? _amount;

	public int ChangedAmount { get; private set; }

	public int LaunderingAmount { get; private set; }

	public int Value => 0;

	public bool HasAmount => false;

	public void SetAmount(int? amount)
	{
	}

	public void AddChangedAmount(int value)
	{
	}

	public void AddAmount(int value)
	{
	}

	public void SetLaunderingAmount(int amount)
	{
	}

	public void ResetChangedAmount()
	{
	}
}
