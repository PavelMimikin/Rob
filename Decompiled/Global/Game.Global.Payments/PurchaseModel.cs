using Models.References.Transaction;

namespace Game.Global.Payments;

public class PurchaseModel
{
	public TransactionDescription Transaction { get; }

	public TransactionTierDescription Tier => null;

	public string OrderId { get; }

	public string TransactionId { get; }

	public PurchaseState State { get; private set; }

	public PurchaseModel(TransactionDescription transaction, string orderId, string transactionId)
	{
	}

	public void SetState(PurchaseState state)
	{
	}
}
