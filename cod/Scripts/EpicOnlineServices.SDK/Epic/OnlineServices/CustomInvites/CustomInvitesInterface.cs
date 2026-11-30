using System;

namespace Epic.OnlineServices.CustomInvites
{
	public sealed class CustomInvitesInterface : Handle
	{
		public const int ACCEPTREQUESTTOJOIN_API_LATEST = 1;

		public const int ADDNOTIFYCUSTOMINVITEACCEPTED_API_LATEST = 1;

		public const int ADDNOTIFYCUSTOMINVITERECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYCUSTOMINVITEREJECTED_API_LATEST = 1;

		public const int ADDNOTIFYREQUESTTOJOINACCEPTED_API_LATEST = 1;

		public const int ADDNOTIFYREQUESTTOJOINRECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYREQUESTTOJOINREJECTED_API_LATEST = 1;

		public const int ADDNOTIFYREQUESTTOJOINRESPONSERECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYSENDCUSTOMNATIVEINVITEREQUESTED_API_LATEST = 1;

		public const int DISABLEREQUESTTOJOIN_API_LATEST = 1;

		public const int FINALIZEINVITE_API_LATEST = 1;

		public const int MAX_PAYLOAD_LENGTH = 500;

		public const int REJECTREQUESTTOJOIN_API_LATEST = 1;

		public const int SENDCUSTOMINVITE_API_LATEST = 1;

		public const int SENDREQUESTTOJOIN_API_LATEST = 1;

		public const int SETCUSTOMINVITE_API_LATEST = 1;

		public CustomInvitesInterface()
		{
		}

		public CustomInvitesInterface(IntPtr innerHandle)
		{
		}

		public void AcceptRequestToJoin(ref AcceptRequestToJoinOptions options, object clientData, OnAcceptRequestToJoinCallback completionDelegate)
		{
		}

		public ulong AddNotifyCustomInviteAccepted(ref AddNotifyCustomInviteAcceptedOptions options, object clientData, OnCustomInviteAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyCustomInviteReceived(ref AddNotifyCustomInviteReceivedOptions options, object clientData, OnCustomInviteReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyCustomInviteRejected(ref AddNotifyCustomInviteRejectedOptions options, object clientData, OnCustomInviteRejectedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyRequestToJoinAccepted(ref AddNotifyRequestToJoinAcceptedOptions options, object clientData, OnRequestToJoinAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyRequestToJoinReceived(ref AddNotifyRequestToJoinReceivedOptions options, object clientData, OnRequestToJoinReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyRequestToJoinRejected(ref AddNotifyRequestToJoinRejectedOptions options, object clientData, OnRequestToJoinRejectedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyRequestToJoinResponseReceived(ref AddNotifyRequestToJoinResponseReceivedOptions options, object clientData, OnRequestToJoinResponseReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifySendCustomNativeInviteRequested(ref AddNotifySendCustomNativeInviteRequestedOptions options, object clientData, OnSendCustomNativeInviteRequestedCallback notificationFn)
		{
			return 0uL;
		}

		public Result DisableRequestToJoin(ref DisableRequestToJoinOptions options)
		{
			return Result.Success;
		}

		public Result FinalizeInvite(ref FinalizeInviteOptions options)
		{
			return Result.Success;
		}

		public void RejectRequestToJoin(ref RejectRequestToJoinOptions options, object clientData, OnRejectRequestToJoinCallback completionDelegate)
		{
		}

		public void RemoveNotifyCustomInviteAccepted(ulong inId)
		{
		}

		public void RemoveNotifyCustomInviteReceived(ulong inId)
		{
		}

		public void RemoveNotifyCustomInviteRejected(ulong inId)
		{
		}

		public void RemoveNotifyRequestToJoinAccepted(ulong inId)
		{
		}

		public void RemoveNotifyRequestToJoinReceived(ulong inId)
		{
		}

		public void RemoveNotifyRequestToJoinRejected(ulong inId)
		{
		}

		public void RemoveNotifyRequestToJoinResponseReceived(ulong inId)
		{
		}

		public void RemoveNotifySendCustomNativeInviteRequested(ulong inId)
		{
		}

		public void SendCustomInvite(ref SendCustomInviteOptions options, object clientData, OnSendCustomInviteCallback completionDelegate)
		{
		}

		public void SendRequestToJoin(ref SendRequestToJoinOptions options, object clientData, OnSendRequestToJoinCallback completionDelegate)
		{
		}

		public Result SetCustomInvite(ref SetCustomInviteOptions options)
		{
			return Result.Success;
		}
	}
}
