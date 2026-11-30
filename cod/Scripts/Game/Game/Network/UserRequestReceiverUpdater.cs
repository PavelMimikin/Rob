using ClientCore.ApplyDataUpdater;
using ClientCore.Time;
using Core.Updater;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Network.Connection;

namespace Game.Network
{
	public class UserRequestReceiverUpdater : IUpdater
	{
		private readonly IRoomConnection _connection;

		private readonly IData _userData;

		private readonly ReceivedRequestsModel _receivedRequestsModel;

		private readonly IReadBinarySerializer _fromSerializer;

		private readonly IReadBinarySerializer _updateSerializer;

		private readonly ClientServerShiftModel _shiftModel;

		public UserRequestReceiverUpdater(IRoomConnection connection, IData userData, UserTimeModel timeModel, ReceivedRequestsModel receivedRequestsModel)
		{
		}

		public void Update()
		{
		}

		private void ResetTime(long serverTs, long clientReceiveTs, int rtt)
		{
		}

		private void AddClientServerShift(long serverTs, long clientReceiveTs, long rtt)
		{
		}
	}
}
