using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionsInterface : Handle
	{
		public const int ACTIVESESSION_COPYINFO_API_LATEST = 1;

		public const int ACTIVESESSION_GETREGISTEREDPLAYERBYINDEX_API_LATEST = 1;

		public const int ACTIVESESSION_GETREGISTEREDPLAYERCOUNT_API_LATEST = 1;

		public const int ACTIVESESSION_INFO_API_LATEST = 1;

		public const int ADDNOTIFYJOINSESSIONACCEPTED_API_LATEST = 1;

		public const int ADDNOTIFYLEAVESESSIONREQUESTED_API_LATEST = 1;

		public const int ADDNOTIFYSENDSESSIONNATIVEINVITEREQUESTED_API_LATEST = 1;

		public const int ADDNOTIFYSESSIONINVITEACCEPTED_API_LATEST = 1;

		public const int ADDNOTIFYSESSIONINVITERECEIVED_API_LATEST = 1;

		public const int ADDNOTIFYSESSIONINVITEREJECTED_API_LATEST = 1;

		public const int ATTRIBUTEDATA_API_LATEST = 1;

		public const int COPYACTIVESESSIONHANDLE_API_LATEST = 1;

		public const int COPYSESSIONHANDLEBYINVITEID_API_LATEST = 1;

		public const int COPYSESSIONHANDLEBYUIEVENTID_API_LATEST = 1;

		public const int COPYSESSIONHANDLEFORPRESENCE_API_LATEST = 1;

		public const int CREATESESSIONMODIFICATION_API_LATEST = 5;

		public const int CREATESESSIONSEARCH_API_LATEST = 1;

		public const int DESTROYSESSION_API_LATEST = 1;

		public const int DUMPSESSIONSTATE_API_LATEST = 1;

		public const int ENDSESSION_API_LATEST = 1;

		public const int GETINVITECOUNT_API_LATEST = 1;

		public const int GETINVITEIDBYINDEX_API_LATEST = 1;

		public const int INVITEID_MAX_LENGTH = 64;

		public const int ISUSERINSESSION_API_LATEST = 1;

		public const int JOINSESSION_API_LATEST = 2;

		public const int MAXREGISTEREDPLAYERS = 1000;

		public const int MAX_SEARCH_RESULTS = 200;

		public const int QUERYINVITES_API_LATEST = 1;

		public const int REGISTERPLAYERS_API_LATEST = 3;

		public const int REJECTINVITE_API_LATEST = 1;

		public static readonly Utf8String SEARCH_BUCKET_ID;

		public static readonly Utf8String SEARCH_EMPTY_SERVERS_ONLY;

		public static readonly Utf8String SEARCH_MINSLOTSAVAILABLE;

		public static readonly Utf8String SEARCH_NONEMPTY_SERVERS_ONLY;

		public const int SENDINVITE_API_LATEST = 1;

		public const int SESSIONATTRIBUTEDATA_API_LATEST = 1;

		public const int SESSIONATTRIBUTE_API_LATEST = 1;

		public const int SESSIONDETAILS_ATTRIBUTE_API_LATEST = 1;

		public const int SESSIONDETAILS_COPYINFO_API_LATEST = 1;

		public const int SESSIONDETAILS_COPYSESSIONATTRIBUTEBYINDEX_API_LATEST = 1;

		public const int SESSIONDETAILS_COPYSESSIONATTRIBUTEBYKEY_API_LATEST = 1;

		public const int SESSIONDETAILS_GETSESSIONATTRIBUTECOUNT_API_LATEST = 1;

		public const int SESSIONDETAILS_INFO_API_LATEST = 2;

		public const int SESSIONDETAILS_SETTINGS_API_LATEST = 4;

		public const int SESSIONMODIFICATION_ADDATTRIBUTE_API_LATEST = 2;

		public const int SESSIONMODIFICATION_MAX_SESSIONIDOVERRIDE_LENGTH = 64;

		public const int SESSIONMODIFICATION_MAX_SESSION_ATTRIBUTES = 64;

		public const int SESSIONMODIFICATION_MAX_SESSION_ATTRIBUTE_LENGTH = 64;

		public const int SESSIONMODIFICATION_MIN_SESSIONIDOVERRIDE_LENGTH = 16;

		public const int SESSIONMODIFICATION_REMOVEATTRIBUTE_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETALLOWEDPLATFORMIDS_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETBUCKETID_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETHOSTADDRESS_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETINVITESALLOWED_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETJOININPROGRESSALLOWED_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETMAXPLAYERS_API_LATEST = 1;

		public const int SESSIONMODIFICATION_SETPERMISSIONLEVEL_API_LATEST = 1;

		public const int SESSIONSEARCH_COPYSEARCHRESULTBYINDEX_API_LATEST = 1;

		public const int SESSIONSEARCH_FIND_API_LATEST = 2;

		public const int SESSIONSEARCH_GETSEARCHRESULTCOUNT_API_LATEST = 1;

		public const int SESSIONSEARCH_REMOVEPARAMETER_API_LATEST = 1;

		public const int SESSIONSEARCH_SETMAXSEARCHRESULTS_API_LATEST = 1;

		public const int SESSIONSEARCH_SETPARAMETER_API_LATEST = 1;

		public const int SESSIONSEARCH_SETSESSIONID_API_LATEST = 1;

		public const int SESSIONSEARCH_SETTARGETUSERID_API_LATEST = 1;

		public const int STARTSESSION_API_LATEST = 1;

		public const int UNREGISTERPLAYERS_API_LATEST = 2;

		public const int UPDATESESSIONMODIFICATION_API_LATEST = 1;

		public const int UPDATESESSION_API_LATEST = 1;

		public SessionsInterface()
		{
		}

		public SessionsInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyJoinSessionAccepted(ref AddNotifyJoinSessionAcceptedOptions options, object clientData, OnJoinSessionAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyLeaveSessionRequested(ref AddNotifyLeaveSessionRequestedOptions options, object clientData, OnLeaveSessionRequestedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifySendSessionNativeInviteRequested(ref AddNotifySendSessionNativeInviteRequestedOptions options, object clientData, OnSendSessionNativeInviteRequestedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifySessionInviteAccepted(ref AddNotifySessionInviteAcceptedOptions options, object clientData, OnSessionInviteAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifySessionInviteReceived(ref AddNotifySessionInviteReceivedOptions options, object clientData, OnSessionInviteReceivedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifySessionInviteRejected(ref AddNotifySessionInviteRejectedOptions options, object clientData, OnSessionInviteRejectedCallback notificationFn)
		{
			return 0uL;
		}

		public Result CopyActiveSessionHandle(ref CopyActiveSessionHandleOptions options, out ActiveSession outSessionHandle)
		{
			outSessionHandle = null;
			return Result.Success;
		}

		public Result CopySessionHandleByInviteId(ref CopySessionHandleByInviteIdOptions options, out SessionDetails outSessionHandle)
		{
			outSessionHandle = null;
			return Result.Success;
		}

		public Result CopySessionHandleByUiEventId(ref CopySessionHandleByUiEventIdOptions options, out SessionDetails outSessionHandle)
		{
			outSessionHandle = null;
			return Result.Success;
		}

		public Result CopySessionHandleForPresence(ref CopySessionHandleForPresenceOptions options, out SessionDetails outSessionHandle)
		{
			outSessionHandle = null;
			return Result.Success;
		}

		public Result CreateSessionModification(ref CreateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
		{
			outSessionModificationHandle = null;
			return Result.Success;
		}

		public Result CreateSessionSearch(ref CreateSessionSearchOptions options, out SessionSearch outSessionSearchHandle)
		{
			outSessionSearchHandle = null;
			return Result.Success;
		}

		public void DestroySession(ref DestroySessionOptions options, object clientData, OnDestroySessionCallback completionDelegate)
		{
		}

		public Result DumpSessionState(ref DumpSessionStateOptions options)
		{
			return Result.Success;
		}

		public void EndSession(ref EndSessionOptions options, object clientData, OnEndSessionCallback completionDelegate)
		{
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

		public Result IsUserInSession(ref IsUserInSessionOptions options)
		{
			return Result.Success;
		}

		public void JoinSession(ref JoinSessionOptions options, object clientData, OnJoinSessionCallback completionDelegate)
		{
		}

		public void QueryInvites(ref QueryInvitesOptions options, object clientData, OnQueryInvitesCallback completionDelegate)
		{
		}

		public void RegisterPlayers(ref RegisterPlayersOptions options, object clientData, OnRegisterPlayersCallback completionDelegate)
		{
		}

		public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
		{
		}

		public void RemoveNotifyJoinSessionAccepted(ulong inId)
		{
		}

		public void RemoveNotifyLeaveSessionRequested(ulong inId)
		{
		}

		public void RemoveNotifySendSessionNativeInviteRequested(ulong inId)
		{
		}

		public void RemoveNotifySessionInviteAccepted(ulong inId)
		{
		}

		public void RemoveNotifySessionInviteReceived(ulong inId)
		{
		}

		public void RemoveNotifySessionInviteRejected(ulong inId)
		{
		}

		public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
		{
		}

		public void StartSession(ref StartSessionOptions options, object clientData, OnStartSessionCallback completionDelegate)
		{
		}

		public void UnregisterPlayers(ref UnregisterPlayersOptions options, object clientData, OnUnregisterPlayersCallback completionDelegate)
		{
		}

		public void UpdateSession(ref UpdateSessionOptions options, object clientData, OnUpdateSessionCallback completionDelegate)
		{
		}

		public Result UpdateSessionModification(ref UpdateSessionModificationOptions options, out SessionModification outSessionModificationHandle)
		{
			outSessionModificationHandle = null;
			return Result.Success;
		}
	}
}
