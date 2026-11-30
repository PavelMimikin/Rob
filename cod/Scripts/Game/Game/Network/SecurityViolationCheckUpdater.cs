using Core.Updater;
using Game.Start;
using GameStates;

namespace Game.Network
{
	public class SecurityViolationCheckUpdater : IUpdater
	{
		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly GameErrorHandler _gameErrorHandler;

		public SecurityViolationCheckUpdater(GameModel model, GameErrorHandler gameErrorHandler)
		{
		}

		public void Update()
		{
		}
	}
}
