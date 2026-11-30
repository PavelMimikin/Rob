using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request.Receipt;

namespace Framework.Http.Protocol.Pps
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IPpsProtocol
	{
		IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> AppleAppStoreJws(string url, string uid, AppleAppStoreJwtReceipt receipt);

		IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> GooglePlay(string url, string uid, GooglePlayReceipt receipt);

		IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Steam(string url, string uid, SteamReceipt receipt);

		IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Samsung(string url, string uid, SamsungReceipt receipt);

		IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Test(string url, string uid, TestReceipt receipt);
	}
}
