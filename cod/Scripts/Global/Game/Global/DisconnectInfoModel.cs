using ClientCore.ApplyDataUpdater;

namespace Game.Global
{
	public class DisconnectInfoModel
	{
		private readonly ReceivedRequestsModel _packetReceivedModel;

		public bool IsDisconnect;

		public long DisconnectedTs;

		private const long LockEffectTime = 5000L;

		public bool IsInitPacket
		{
			get
			{
				return false;
			}
		}

		public DisconnectInfoModel(ReceivedRequestsModel packetReceivedModel)
		{
		}

		public void Disconnect()
		{
		}

		public void SetTs(long ts)
		{
		}

		public bool GetHideEffect(double ts)
		{
			return false;
		}
	}
}
