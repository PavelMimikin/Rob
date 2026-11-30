using Framework.Async.Awaiter;
using Framework.Core.Either;
using Network.Config;

namespace Game.Start
{
	public class OfflineConfigProvider : IConfigProvider
	{
		private readonly Awaiter<IEither<StartGameError, GameConfig>> _awaiter;

		public IAwaiter<IEither<StartGameError, GameConfig>> Provide()
		{
			return null;
		}
	}
}
