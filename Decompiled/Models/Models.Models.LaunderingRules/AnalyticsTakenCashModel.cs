namespace Models.Models.LaunderingRules;

public class AnalyticsTakenCashModel
{
	public bool HasCash => false;

	public int MoneyWorkbenchEntityId { get; set; }

	public int Amount { get; set; }

	public void Clear()
	{
	}
}
