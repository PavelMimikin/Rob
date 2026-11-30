using System.Collections.Generic;
using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time;
using Core.Updater;
using GameStates;
using Network.Connection;

namespace Game.Battle
{
	public class NetworkStatusUpdater : IUpdater
	{
		private readonly IBattleInputDataModel _battleInputDataModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly TimeModel _timeModel;

		private readonly NetworkConnectionStatusModel _networkConnectionStatusModel;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly HashSet<long> _setInputLostTicks;

		private readonly Queue<long> _queueInputLostTicks;

		private readonly InterpolateLostModel _lostPacketModel;

		private readonly InterpolateLostModel _lostInputModel;

		private long _oldTickIndex;

		private const int MaxQueueCount = 100;

		private long _sendInput;

		private long _lostInput;

		public NetworkStatusUpdater(IBattleInputDataModel battleInputDataModel, IRoomConnection roomConnectionsBattle, TimeModel timeModel, NetworkConnectionStatusModel networkConnectionStatusModel, RoomConnectionInfo battleConnectionInfo)
		{
		}

		public void Update()
		{
		}

		private void UpdateInputLost()
		{
		}
	}
}
