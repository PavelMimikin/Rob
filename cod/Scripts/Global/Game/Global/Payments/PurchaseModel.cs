using System.Runtime.CompilerServices;
using Models.References.Transaction;

namespace Game.Global.Payments
{
	public class PurchaseModel
	{
		[CompilerGenerated]
		private readonly TransactionDescription _003CTransaction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003COrderId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CTransactionId_003Ek__BackingField;

		public TransactionDescription Transaction
		{
			[CompilerGenerated]
			get
			{
				return _003CTransaction_003Ek__BackingField;
			}
		}

		public TransactionTierDescription Tier
		{
			get
			{
				return null;
			}
		}

		public string OrderId
		{
			[CompilerGenerated]
			get
			{
				return _003COrderId_003Ek__BackingField;
			}
		}

		public string TransactionId
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactionId_003Ek__BackingField;
			}
		}

		public PurchaseState State { get; private set; }

		public PurchaseModel(TransactionDescription transaction, string orderId, string transactionId)
		{
		}

		public void SetState(PurchaseState state)
		{
		}
	}
}
