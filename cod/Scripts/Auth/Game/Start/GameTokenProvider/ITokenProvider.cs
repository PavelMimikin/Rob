using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Game.Start.GameTokenProvider
{
	public interface ITokenProvider
	{
		IAwaiter<IEither<StartGameError, string>> Provide();
	}
}
