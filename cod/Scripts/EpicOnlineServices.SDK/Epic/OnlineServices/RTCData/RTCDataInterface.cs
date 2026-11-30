using System;

namespace Epic.OnlineServices.RTCData
{
	public sealed class RTCDataInterface : Handle
	{
		public const int ADDNOTIFYDATARECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

		public const int MAX_PACKET_SIZE = 1170;

		public const int SENDDATA_API_LATEST = 1;

		public const int UPDATERECEIVING_API_LATEST = 1;

		public const int UPDATESENDING_API_LATEST = 1;

		public RTCDataInterface()
		{
		}

		public RTCDataInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyDataReceived(ref AddNotifyDataReceivedOptions options, object clientData, OnDataReceivedCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
		{
			return 0uL;
		}

		public void RemoveNotifyDataReceived(ulong notificationId)
		{
		}

		public void RemoveNotifyParticipantUpdated(ulong notificationId)
		{
		}

		public Result SendData(ref SendDataOptions options)
		{
			return Result.Success;
		}

		public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
		{
		}

		public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
		{
		}
	}
}
