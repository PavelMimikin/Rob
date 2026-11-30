using System;

namespace Epic.OnlineServices.Friends
{
	public sealed class FriendsInterface : Handle
	{
		public const int ACCEPTINVITE_API_LATEST = 1;

		public const int ADDNOTIFYBLOCKEDUSERSUPDATE_API_LATEST = 1;

		public const int ADDNOTIFYFRIENDSUPDATE_API_LATEST = 1;

		public const int GETBLOCKEDUSERATINDEX_API_LATEST = 1;

		public const int GETBLOCKEDUSERSCOUNT_API_LATEST = 1;

		public const int GETFRIENDATINDEX_API_LATEST = 1;

		public const int GETFRIENDSCOUNT_API_LATEST = 1;

		public const int GETSTATUS_API_LATEST = 1;

		public const int QUERYFRIENDS_API_LATEST = 1;

		public const int REJECTINVITE_API_LATEST = 1;

		public const int SENDINVITE_API_LATEST = 1;

		public FriendsInterface()
		{
		}

		public FriendsInterface(IntPtr innerHandle)
		{
		}

		public void AcceptInvite(ref AcceptInviteOptions options, object clientData, OnAcceptInviteCallback completionDelegate)
		{
		}

		public ulong AddNotifyBlockedUsersUpdate(ref AddNotifyBlockedUsersUpdateOptions options, object clientData, OnBlockedUsersUpdateCallback blockedUsersUpdateHandler)
		{
			return 0uL;
		}

		public ulong AddNotifyFriendsUpdate(ref AddNotifyFriendsUpdateOptions options, object clientData, OnFriendsUpdateCallback friendsUpdateHandler)
		{
			return 0uL;
		}

		public EpicAccountId GetBlockedUserAtIndex(ref GetBlockedUserAtIndexOptions options)
		{
			return null;
		}

		public int GetBlockedUsersCount(ref GetBlockedUsersCountOptions options)
		{
			return 0;
		}

		public EpicAccountId GetFriendAtIndex(ref GetFriendAtIndexOptions options)
		{
			return null;
		}

		public int GetFriendsCount(ref GetFriendsCountOptions options)
		{
			return 0;
		}

		public FriendsStatus GetStatus(ref GetStatusOptions options)
		{
			return FriendsStatus.NotFriends;
		}

		public void QueryFriends(ref QueryFriendsOptions options, object clientData, OnQueryFriendsCallback completionDelegate)
		{
		}

		public void RejectInvite(ref RejectInviteOptions options, object clientData, OnRejectInviteCallback completionDelegate)
		{
		}

		public void RemoveNotifyBlockedUsersUpdate(ulong notificationId)
		{
		}

		public void RemoveNotifyFriendsUpdate(ulong notificationId)
		{
		}

		public void SendInvite(ref SendInviteOptions options, object clientData, OnSendInviteCallback completionDelegate)
		{
		}
	}
}
