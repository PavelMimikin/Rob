using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request.Receipt;
using Framework.Http.HttpTransport;

namespace Framework.Http.Protocol.Pps
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class PpsProtocol : IPpsProtocol
	{
		private readonly IHttpTransport _transport;

		public PpsProtocol(IHttpTransport transport)
		{
		}

		public IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> AppleAppStoreJws(string url, string uid, AppleAppStoreJwtReceipt receipt)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> GooglePlay(string url, string uid, GooglePlayReceipt receipt)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Steam(string url, string uid, SteamReceipt receipt)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Samsung(string url, string uid, SamsungReceipt receipt)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Test(string url, string uid, TestReceipt receipt)
		{
			return null;
		}

		private IAwaiter<IEither<ProtocolError<ReceiptError>, Unit>> Send<TReceipt>(string url, string path, string uid, TReceipt receipt, JsonTypeInfo<TReceipt> receiptTypeInfo)
		{
			return null;
		}
	}
}
