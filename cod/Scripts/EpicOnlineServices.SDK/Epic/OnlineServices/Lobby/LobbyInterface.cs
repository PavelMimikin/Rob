using System;

namespace Epic.OnlineServices.Lobby
{
	public sealed class LobbyInterface : Handle
	{
		public const int ADDNOTIFYJOINLOBBYACCEPTED_API_LATEST = 1;

		public const int ADDNOTIFYLEAVELOBBYREQUESTED_API_LATEST = 1;

		public const int ADDNOTIFYLOBBYINVITEACCEPTED_API_LATEST = 1;

		public const int ADDNOTIFYLOBBYINVITERECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYLOBBYINVITEREJECTED_API_LATEST = 1;

		public const int ADDNOTIFYLOBBYMEMBERSTATUSRECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYLOBBYMEMBERUPDATERECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYLOBBYUPDATERECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYRTCROOMCONNECTIONCHANGED_API_LATEST = 2;

		public const int ADDNOTIFYSENDLOBBYNATIVEINVITEREQUESTED_API_LATEST = 1;

		public const int ATTRIBUTEDATA_API_LATEST = 1;

		public const int ATTRIBUTE_API_LATEST = 1;

		public const int COPYLOBBYDETAILSHANDLEBYINVITEID_API_LATEST = 1;

		public const int COPYLOBBYDETAILSHANDLEBYUIEVENTID_API_LATEST = 1;

		public const int COPYLOBBYDETAILSHANDLE_API_LATEST = 1;

		public const int CREATELOBBYSEARCH_API_LATEST = 1;

		public const int CREATELOBBY_API_LATEST = 10;

		public const int DESTROYLOBBY_API_LATEST = 1;

		public const int GETCONNECTSTRING_API_LATEST = 1;

		public const int GETCONNECTSTRING_BUFFER_SIZE = 256;

		public const int GETINVITECOUNT_API_LATEST = 1;

		public const int GETINVITEIDBYINDEX_API_LATEST = 1;

		public const int GETRTCROOMNAME_API_LATEST = 1;

		public const int HARDMUTEMEMBER_API_LATEST = 1;

		public const int INVITEID_MAX_LENGTH = 64;

		public const int ISRTCROOMCONNECTED_API_LATEST = 1;

		public const int JOINLOBBYBYID_API_LATEST = 3;

		public const int JOINLOBBY_API_LATEST = 5;

		public const int JOINRTCROOM_API_LATEST = 1;

		public const int KICKMEMBER_API_LATEST = 1;

		public const int LEAVELOBBY_API_LATEST = 1;

		public const int LEAVERTCROOM_API_LATEST = 1;

		public const int LOBBYDETAILS_COPYATTRIBUTEBYINDEX_API_LATEST = 1;

		public const int LOBBYDETAILS_COPYATTRIBUTEBYKEY_API_LATEST = 1;

		public const int LOBBYDETAILS_COPYINFO_API_LATEST = 1;

		public const int LOBBYDETAILS_COPYMEMBERATTRIBUTEBYINDEX_API_LATEST = 1;

		public const int LOBBYDETAILS_COPYMEMBERATTRIBUTEBYKEY_API_LATEST = 1;

		public const int LOBBYDETAILS_COPYMEMBERINFO_API_LATEST = 1;

		public const int LOBBYDETAILS_GETATTRIBUTECOUNT_API_LATEST = 1;

		public const int LOBBYDETAILS_GETLOBBYOWNER_API_LATEST = 1;

		public const int LOBBYDETAILS_GETMEMBERATTRIBUTECOUNT_API_LATEST = 1;

		public const int LOBBYDETAILS_GETMEMBERBYINDEX_API_LATEST = 1;

		public const int LOBBYDETAILS_GETMEMBERCOUNT_API_LATEST = 1;

		public const int LOBBYDETAILS_INFO_API_LATEST = 3;

		public const int LOBBYDETAILS_MEMBERINFO_API_LATEST = 1;

		public const int LOBBYMODIFICATION_ADDATTRIBUTE_API_LATEST = 2;

		public const int LOBBYMODIFICATION_ADDMEMBERATTRIBUTE_API_LATEST = 2;

		public const int LOBBYMODIFICATION_MAX_ATTRIBUTES = 64;

		public const int LOBBYMODIFICATION_MAX_ATTRIBUTE_LENGTH = 64;

		public const int LOBBYMODIFICATION_REMOVEATTRIBUTE_API_LATEST = 1;

		public const int LOBBYMODIFICATION_REMOVEMEMBERATTRIBUTE_API_LATEST = 1;

		public const int LOBBYMODIFICATION_SETALLOWEDPLATFORMIDS_API_LATEST = 1;

		public const int LOBBYMODIFICATION_SETBUCKETID_API_LATEST = 1;

		public const int LOBBYMODIFICATION_SETINVITESALLOWED_API_LATEST = 1;

		public const int LOBBYMODIFICATION_SETMAXMEMBERS_API_LATEST = 1;

		public const int LOBBYMODIFICATION_SETPERMISSIONLEVEL_API_LATEST = 1;

		public const int LOBBYSEARCH_COPYSEARCHRESULTBYINDEX_API_LATEST = 1;

		public const int LOBBYSEARCH_FIND_API_LATEST = 1;

		public const int LOBBYSEARCH_GETSEARCHRESULTCOUNT_API_LATEST = 1;

		public const int LOBBYSEARCH_REMOVEPARAMETER_API_LATEST = 1;

		public const int LOBBYSEARCH_SETLOBBYID_API_LATEST = 1;

		public const int LOBBYSEARCH_SETMAXRESULTS_API_LATEST = 1;

		public const int LOBBYSEARCH_SETPARAMETER_API_LATEST = 1;

		public const int LOBBYSEARCH_SETTARGETUSERID_API_LATEST = 1;

		public const int LOCALRTCOPTIONS_API_LATEST = 2;

		public const int MAX_LOBBIES = 16;

		public const int MAX_LOBBYIDOVERRIDE_LENGTH = 60;

		public const int MAX_LOBBY_MEMBERS = 64;

		public const int MAX_SEARCH_RESULTS = 200;

		public const int MIN_LOBBYIDOVERRIDE_LENGTH = 4;

		public const int PARSECONNECTSTRING_API_LATEST = 1;

		public const int PARSECONNECTSTRING_BUFFER_SIZE = 256;

		public const int PROMOTEMEMBER_API_LATEST = 1;

		public const int QUERYINVITES_API_LATEST = 1;

		public const int REJECTINVITE_API_LATEST = 1;

		public static readonly Utf8String SEARCH_BUCKET_ID;

		public static readonly Utf8String SEARCH_MINCURRENTMEMBERS;

		public static readonly Utf8String SEARCH_MINSLOTSAVAILABLE;

		public const int SENDINVITE_API_LATEST = 1;

		public const int UPDATELOBBYMODIFICATION_API_LATEST = 1;

		public const int UPDATELOBBY_API_LATEST = 1;

		public LobbyInterface()
		{
		}

		public LobbyInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyJoinLobbyAccepted(ref AddNotifyJoinLobbyAcceptedOptions options, object clientData, OnJoinLobbyAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLeaveLobbyRequested(ref AddNotifyLeaveLobbyRequestedOptions options, object clientData, OnLeaveLobbyRequestedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLobbyInviteAccepted(ref AddNotifyLobbyInviteAcceptedOptions options, object clientData, OnLobbyInviteAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLobbyInviteReceived(ref AddNotifyLobbyInviteReceivedOptions options, object clientData, OnLobbyInviteReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLobbyInviteRejected(ref AddNotifyLobbyInviteRejectedOptions options, object clientData, OnLobbyInviteRejectedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLobbyMemberStatusReceived(ref AddNotifyLobbyMemberStatusReceivedOptions options, object clientData, OnLobbyMemberStatusReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLobbyMemberUpdateReceived(ref AddNotifyLobbyMemberUpdateReceivedOptions options, object clientData, OnLobbyMemberUpdateReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLobbyUpdateReceived(ref AddNotifyLobbyUpdateReceivedOptions options, object clientData, OnLobbyUpdateReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyRTCRoomConnectionChanged(ref AddNotifyRTCRoomConnectionChangedOptions options, object clientData, OnRTCRoomConnectionChangedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifySendLobbyNativeInviteRequested(ref AddNotifySendLobbyNativeInviteRequestedOptions options, object clientData, OnSendLobbyNativeInviteRequestedCallback notificationFn)
		{
			return 0uL;
		}

		public Result CopyLobbyDetailsHandle(ref CopyLobbyDetailsHandleOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			outLobbyDetailsHandle = null;
			return Result.Success;
		}

		public Result CopyLobbyDetailsHandleByInviteId(ref CopyLobbyDetailsHandleByInviteIdOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			outLobbyDetailsHandle = null;
			return Result.Success;
		}

		public Result CopyLobbyDetailsHandleByUiEventId(ref CopyLobbyDetailsHandleByUiEventIdOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			outLobbyDetailsHandle = null;
			return Result.Success;
		}

		public void CreateLobby(ref CreateLobbyOptions options, object clientData, OnCreateLobbyCallback completionDelegate)
		{
		}

		public Result CreateLobbySearch(ref CreateLobbySearchOptions options, out LobbySearch outLobbySearchHandle)
		{
			outLobbySearchHandle = null;
			return Result.Success;
		}

		public void DestroyLobby(ref DestroyLobbyOptions options, object clientData, OnDestroyLobbyCallback completionDelegate)
		{
		}

		public Result GetConnectString(ref GetConnectStringOptions options, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public uint GetInviteCount(ref GetInviteCountOptions options)
		{
			return 0u;
		}

		public Result GetInviteIdByIndex(ref GetInviteIdByIndexOptions options, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public Result GetRTCRoomName(ref GetRTCRoomNameOptions options, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public void HardMuteMember(ref HardMuteMemberOptions options, object clientData, OnHardMuteMemberCallback completionDelegate)
		{
		}

		public Result IsRTCRoomConnected(ref IsRTCRoomConnectedOptions options, out bool outIsConnected)
		{
			outIsConnected = default(bool);
			return Result.Success;
		}

		public void JoinLobby(ref JoinLobbyOptions options, object clientData, OnJoinLobbyCallback completionDelegate)
		{
		}

		public void JoinLobbyById(ref JoinLobbyByIdOptions options, object clientData, OnJoinLobbyByIdCallback completionDelegate)
		{
		}

		public void JoinRTCRoom(ref JoinRTCRoomOptions options, object clientData, OnJoinRTCRoomCallback completionDelegate)
		{
		}

		public void KickMember(ref KickMemberOptions options, object clientData, OnKickMemberCallback completionDelegate)
		{
		}

		public void LeaveLobby(ref LeaveLobbyOptions options, object clientData, OnLeaveLobbyCallback completionDelegate)
		{
		}

		public void LeaveRTCRoom(ref LeaveRTCRoomOptions options, object clientData, OnLeaveRTCRoomCallback completionDelegate)
		{
		}

		public Result ParseConnectString(ref ParseConnectStringOptions options, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public void PromoteMember(ref PromoteMemberOptions options, object clientData, OnPromoteMemberCallback completionDelegate)
		{
		}

		public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
		{
		}

		public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
		{
		}

		public void RemoveNotifyJoinLobbyAccepted(ulong inId)
		{
		}

		public void RemoveNotifyLeaveLobbyRequested(ulong inId)
		{
		}

		public void RemoveNotifyLobbyInviteAccepted(ulong inId)
		{
		}

		public void RemoveNotifyLobbyInviteReceived(ulong inId)
		{
		}

		public void RemoveNotifyLobbyInviteRejected(ulong inId)
		{
		}

		public void RemoveNotifyLobbyMemberStatusReceived(ulong inId)
		{
		}

		public void RemoveNotifyLobbyMemberUpdateReceived(ulong inId)
		{
		}

		public void RemoveNotifyLobbyUpdateReceived(ulong inId)
		{
		}

		public void RemoveNotifyRTCRoomConnectionChanged(ulong inId)
		{
		}

		public void RemoveNotifySendLobbyNativeInviteRequested(ulong inId)
		{
		}

		public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
		{
		}

		public void UpdateLobby(ref UpdateLobbyOptions options, object clientData, OnUpdateLobbyCallback completionDelegate)
		{
		}

		public Result UpdateLobbyModification(ref UpdateLobbyModificationOptions options, out LobbyModification outLobbyModificationHandle)
		{
			outLobbyModificationHandle = null;
			return Result.Success;
		}
	}
}
