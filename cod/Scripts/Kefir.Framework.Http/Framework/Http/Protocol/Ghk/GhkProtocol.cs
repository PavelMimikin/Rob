using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;
using Framework.Http.HttpTransport;

namespace Framework.Http.Protocol.Ghk
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class GhkProtocol : IGhkProtocol
	{
		private const int _errorStatusCode = 422;

		private readonly IHttpTransport _transport;

		public GhkProtocol(IHttpTransport transport)
		{
		}

		public IAwaiter<IEither<ProtocolError<GuestError>, GuestResponse>> Guest(string url, string deviceId)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<LoginError>, LoginResponse>> Login(string url, Credentials credentials)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<GameError>, GameResponse>> Game(string url, string authToken)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>> GetLink(string url, string authToken)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<LinkError>, Unit>> Link(string url, string authToken, Credentials credentials)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string url, string authToken)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>> OpsToken(string url, string authToken)
		{
			return null;
		}

		public IAwaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>> Legacy(string url, string deviceId, string uid, string token)
		{
			return null;
		}
	}
}
