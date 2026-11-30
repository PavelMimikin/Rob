using ClientCore.Ghl;
using ClientCore.Http;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace ClientCore.GhApiClient
{
	public interface IGhApiClient
	{
		IAwaiter<IEither<HttpFail, GameResponse>> Game(string authToken);

		IAwaiter<IEither<HttpFail, LoginResponse>> LoginTest(string uid);

		IAwaiter<IEither<HttpFail, LoginResponse>> LoginSteam(string ticket);
	}
}
