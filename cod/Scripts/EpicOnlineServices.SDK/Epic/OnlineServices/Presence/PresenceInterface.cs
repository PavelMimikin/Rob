using System;

namespace Epic.OnlineServices.Presence
{
	public sealed class PresenceInterface : Handle
	{
		public const int ADDNOTIFYJOINGAMEACCEPTED_API_LATEST = 2;

		public const int ADDNOTIFYONPRESENCECHANGED_API_LATEST = 1;

		public const int COPYPRESENCE_API_LATEST = 3;

		public const int CREATEPRESENCEMODIFICATION_API_LATEST = 1;

		public const int DATARECORD_API_LATEST = 1;

		public const int DATA_MAX_KEYS = 32;

		public const int DATA_MAX_KEY_LENGTH = 64;

		public const int DATA_MAX_VALUE_LENGTH = 255;

		public const int DELETEDATA_API_LATEST = 1;

		public const int GETJOININFO_API_LATEST = 1;

		public const int HASPRESENCE_API_LATEST = 1;

		public const int INFO_API_LATEST = 3;

		public static readonly Utf8String KEY_PLATFORM_PRESENCE;

		public const int PRESENCEMODIFICATION_DATARECORDID_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_DELETEDATA_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_JOININFO_MAX_LENGTH = 255;

		public const int PRESENCEMODIFICATION_SETDATA_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_SETJOININFO_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_SETRAWRICHTEXT_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_SETSTATUS_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_SETTEMPLATEDATA_API_LATEST = 1;

		public const int PRESENCEMODIFICATION_SETTEMPLATEID_API_LATEST = 1;

		public const int QUERYPRESENCE_API_LATEST = 1;

		public const int RICH_TEXT_MAX_VALUE_LENGTH = 255;

		public const int SETDATA_API_LATEST = 1;

		public const int SETPRESENCE_API_LATEST = 1;

		public const int SETRAWRICHTEXT_API_LATEST = 1;

		public const int SETSTATUS_API_LATEST = 1;

		public PresenceInterface()
		{
		}

		public PresenceInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyJoinGameAccepted(ref AddNotifyJoinGameAcceptedOptions options, object clientData, OnJoinGameAcceptedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyOnPresenceChanged(ref AddNotifyOnPresenceChangedOptions options, object clientData, OnPresenceChangedCallback notificationHandler)
		{
			return 0uL;
		}

		public Result CopyPresence(ref CopyPresenceOptions options, out Info? outPresence)
		{
			outPresence = null;
			return Result.Success;
		}

		public Result CreatePresenceModification(ref CreatePresenceModificationOptions options, out PresenceModification outPresenceModificationHandle)
		{
			outPresenceModificationHandle = null;
			return Result.Success;
		}

		public Result GetJoinInfo(ref GetJoinInfoOptions options, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public bool HasPresence(ref HasPresenceOptions options)
		{
			return false;
		}

		public void QueryPresence(ref QueryPresenceOptions options, object clientData, OnQueryPresenceCompleteCallback completionDelegate)
		{
		}

		public void RemoveNotifyJoinGameAccepted(ulong inId)
		{
		}

		public void RemoveNotifyOnPresenceChanged(ulong notificationId)
		{
		}

		public void SetPresence(ref SetPresenceOptions options, object clientData, SetPresenceCompleteCallback completionDelegate)
		{
		}
	}
}
