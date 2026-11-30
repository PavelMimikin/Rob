using Core.Updater;
using Framework.Core.Now;
using Game.Start;
using GameStates;

namespace Game.Network
{
	public class ConnectionLostUpdater : IUpdater
	{
		private const long MaxDisconnectTime = 180000L;

		private readonly ConnectionState _connectionState;

		private readonly INow _now;

		private readonly GameErrorHandler _gameErrorHandler;

		private bool _isConnected;

		private bool _isConnectionLost;

		private long _startTs;

		public ConnectionLostUpdater(ConnectionState connectionState, GameErrorHandler gameErrorHandler, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
