using ClientCore.Time;
using Core.Updater;
using Game.Global;
using GameStates;

namespace Game.Battle
{
	public class DisconnectionInfoUpdater : IUpdater
	{
		private readonly TimeModel _time;

		private readonly DisconnectInfoModel _disconnectInfoModel;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private long _lastPlayerNowTs;

		public DisconnectionInfoUpdater(TimeModel time, DisconnectInfoModel disconnectInfoModel, RoomConnectionInfo battleConnectionInfo)
		{
		}

		public void Update()
		{
		}
	}
}
