using ClientCore.Payments;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Models.References.Transaction;

namespace Game.Global.Payments
{
	public class EmptyPaymentsProcessor : IPaymentsProcessor
	{
		private static readonly PaymentError _error;

		private readonly PaymentsModel _paymentsModel;

		public bool IsOverlayEnabled
		{
			get
			{
				return false;
			}
		}

		public EmptyPaymentsProcessor(PaymentsModel paymentsModel)
		{
		}

		public IAwaiter<IEither<PaymentError, Unit>> StoreInfo()
		{
			return null;
		}

		public IAwaiter<IEither<PaymentError, PurchaseModel>> CreateOrder(TransactionTierDescription tier)
		{
			return null;
		}

		public IAwaiter<IEither<PaymentError, PurchaseModel>> AuthorizeOrder(PurchaseModel purchase)
		{
			return null;
		}

		public IAwaiter<IEither<PaymentError, Unit>> FinalizeOrder(string orderId)
		{
			return null;
		}

		public bool CancelOrder(string orderId)
		{
			return false;
		}

		public bool ConfirmDelivery(string orderId)
		{
			return false;
		}

		private static IAwaiter<IEither<PaymentError, T>> Failed<T>()
		{
			return null;
		}
	}
}
