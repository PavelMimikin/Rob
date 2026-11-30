using System;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;

namespace Epic.OnlineServices.RTC
{
	public sealed class RTCInterface : Handle
	{
		public const int ADDNOTIFYDISCONNECTED_API_LATEST = 1;

		public const int ADDNOTIFYPARTICIPANTSTATUSCHANGED_API_LATEST = 1;

		public const int ADDNOTIFYROOMBEFOREJOIN_API_LATEST = 1;

		public const int ADDNOTIFYROOMSTATISTICSUPDATED_API_LATEST = 1;

		public const int BLOCKPARTICIPANT_API_LATEST = 1;

		public const int JOINROOM_API_LATEST = 1;

		public const int LEAVEROOM_API_LATEST = 1;

		public const int OPTION_API_LATEST = 1;

		public const int OPTION_KEY_MAXCHARCOUNT = 256;

		public const int OPTION_VALUE_MAXCHARCOUNT = 256;

		public const int PARTICIPANTMETADATA_API_LATEST = 1;

		public const int PARTICIPANTMETADATA_KEY_MAXCHARCOUNT = 256;

		public const int PARTICIPANTMETADATA_VALUE_MAXCHARCOUNT = 256;

		public const int SETROOMSETTING_API_LATEST = 1;

		public const int SETSETTING_API_LATEST = 1;

		public RTCInterface()
		{
		}

		public RTCInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyDisconnected(ref AddNotifyDisconnectedOptions options, object clientData, OnDisconnectedCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyParticipantStatusChanged(ref AddNotifyParticipantStatusChangedOptions options, object clientData, OnParticipantStatusChangedCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyRoomBeforeJoin(ref AddNotifyRoomBeforeJoinOptions options, object clientData, OnRoomBeforeJoinCallback completionDelegate)
		{
			return 0uL;
		}

		public ulong AddNotifyRoomStatisticsUpdated(ref AddNotifyRoomStatisticsUpdatedOptions options, object clientData, OnRoomStatisticsUpdatedCallback completionDelegate)
		{
			return 0uL;
		}

		public void BlockParticipant(ref BlockParticipantOptions options, object clientData, OnBlockParticipantCallback completionDelegate)
		{
		}

		public RTCAudioInterface GetAudioInterface()
		{
			return null;
		}

		public RTCDataInterface GetDataInterface()
		{
			return null;
		}

		public void JoinRoom(ref JoinRoomOptions options, object clientData, OnJoinRoomCallback completionDelegate)
		{
		}

		public void LeaveRoom(ref LeaveRoomOptions options, object clientData, OnLeaveRoomCallback completionDelegate)
		{
		}

		public void RemoveNotifyDisconnected(ulong notificationId)
		{
		}

		public void RemoveNotifyParticipantStatusChanged(ulong notificationId)
		{
		}

		public void RemoveNotifyRoomBeforeJoin(ulong notificationId)
		{
		}

		public void RemoveNotifyRoomStatisticsUpdated(ulong notificationId)
		{
		}

		public Result SetRoomSetting(ref SetRoomSettingOptions options)
		{
			return Result.Success;
		}

		public Result SetSetting(ref SetSettingOptions options)
		{
			return Result.Success;
		}
	}
}
