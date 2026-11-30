using System;
using ClientCore.AckSnapshots;
using ClientCore.DataTickModel;
using ClientCore.Prediction.BattleInputCache;
using ClientCore.Prediction.BattleInputDataModel;
using ClientCore.Time;
using Framework.Ecs.Message;
using Models.Messages;

namespace ClientCore.Prediction.SendBattleInputUpdater
{
	public class SendBattleInputUpdater : ISendBattleInputUpdater
	{
		private const int _inputsPerMessage = 2;

		private readonly IBattleInputDataModel _battleInputDataModel;

		private readonly IDataTickModel _dataTickModel;

		private readonly AckSnapshotsModel _ackSnapshotsModel;

		private readonly TimeModel _time;

		private readonly Action<IMessage> _unreliableSend;

		private long _lastTickIndex;

		private long _lastSentInputIndex;

		private readonly IBattleInputCache _inputsCache;

		private readonly BattleInputMessage _battleInputMessage;

		public SendBattleInputUpdater(IBattleInputDataModel battleInputDataModel, IDataTickModel dataTickModel, AckSnapshotsModel ackSnapshotsModel, TimeModel time, Action<IMessage> unreliableSend)
		{
		}

		public void Update()
		{
		}

		private void SendInput()
		{
		}
	}
}
