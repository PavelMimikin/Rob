using ClientCore.Payments;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Models.References.Transaction;

namespace Game.Global.Payments
{
	public interface IPaymentsProcessor
	{
		bool IsOverlayEnabled { get; }

		IAwaiter<IEither<PaymentError, Unit>> StoreInfo();

		IAwaiter<IEither<PaymentError, PurchaseModel>> CreateOrder(TransactionTierDescription tier);

		IAwaiter<IEither<PaymentError, PurchaseModel>> AuthorizeOrder(PurchaseModel purchase);

		IAwaiter<IEither<PaymentError, Unit>> FinalizeOrder(string orderId);

		bool CancelOrder(string orderId);

		bool ConfirmDelivery(string orderId);
	}
}
