using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;

namespace Framework.Http.Protocol.Ghk
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IGhkProtocol
	{
		IAwaiter<IEither<ProtocolError<GuestError>, GuestResponse>> Guest(string url, string deviceId);

		IAwaiter<IEither<ProtocolError<LoginError>, LoginResponse>> Login(string url, Credentials credentials);

		IAwaiter<IEither<ProtocolError<GameError>, GameResponse>> Game(string url, string authToken);

		IAwaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>> GetLink(string url, string authToken);

		IAwaiter<IEither<ProtocolError<LinkError>, Unit>> Link(string url, string authToken, Credentials credentials);

		IAwaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string url, string authToken);

		IAwaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>> OpsToken(string url, string authToken);

		IAwaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>> Legacy(string url, string deviceId, string uid, string token);
	}
}
