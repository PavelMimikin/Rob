using Framework.Async.Awaiter;
using Network.Config;

namespace Game.Start
{
	public interface IEosInitializer
	{
		IAwaiter<StartGameError> Initialize(Options options, EosConfig eosConfig);
	}
}
