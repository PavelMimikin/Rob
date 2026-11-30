using ClientCore.Payments;
using ClientCore.SteamOps.Requests;
using ClientCore.SteamOps.Responses;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace ClientCore.SteamOps
{
	public interface ISteamOpsApiClient
	{
		IAwaiter<IEither<PaymentError, StoreInfoResponse>> StoreInfo(string steamTicket);

		IAwaiter<IEither<PaymentError, OrderResponse>> CreateOrder(string steamTicket, CreateOrderRequest request);

		IAwaiter<IEither<PaymentError, OrderResponse>> AuthorizeOrder(string steamTicket, long orderId);
	}
}
