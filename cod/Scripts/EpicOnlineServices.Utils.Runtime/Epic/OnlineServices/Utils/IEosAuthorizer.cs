using Epic.OnlineServices.Connect;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Epic.OnlineServices.Utils
{
	public interface IEosAuthorizer
	{
		IAwaiter<IEither<string, IdToken>> Login(ConnectInterface connectInterface);
	}
}
