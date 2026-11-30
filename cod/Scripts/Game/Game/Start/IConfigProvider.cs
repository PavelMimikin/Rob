using Framework.Async.Awaiter;
using Framework.Core.Either;
using Network.Config;

namespace Game.Start
{
	public interface IConfigProvider
	{
		IAwaiter<IEither<StartGameError, GameConfig>> Provide();
	}
}
