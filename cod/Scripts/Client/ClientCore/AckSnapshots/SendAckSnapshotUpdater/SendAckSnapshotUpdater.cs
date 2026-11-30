using System;
using ClientCore.DataTickModel;
using Framework.Ecs.Message;
using Models.Messages;

namespace ClientCore.AckSnapshots.SendAckSnapshotUpdater
{
	public class SendAckSnapshotUpdater : ISendAckSnapshotUpdater
	{
		private readonly Action<IMessage> _unreliableSend;

		private readonly AckSnapshotsModel _ackSnapshotsModel;

		private readonly IDataTickModel _dataTickModel;

		private readonly AckUpdateMessage _message;

		public SendAckSnapshotUpdater(Action<IMessage> unreliableSend, AckSnapshotsModel ackSnapshotsModel, IDataTickModel dataTickModel)
		{
		}

		public void Update()
		{
		}
	}
}
