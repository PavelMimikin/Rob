using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionModification : Handle
	{
		public SessionModification()
		{
		}

		public SessionModification(IntPtr innerHandle)
		{
		}

		public Result AddAttribute(ref SessionModificationAddAttributeOptions options)
		{
			return Result.Success;
		}

		public void Release()
		{
		}

		public Result RemoveAttribute(ref SessionModificationRemoveAttributeOptions options)
		{
			return Result.Success;
		}

		public Result SetAllowedPlatformIds(ref SessionModificationSetAllowedPlatformIdsOptions options)
		{
			return Result.Success;
		}

		public Result SetBucketId(ref SessionModificationSetBucketIdOptions options)
		{
			return Result.Success;
		}

		public Result SetHostAddress(ref SessionModificationSetHostAddressOptions options)
		{
			return Result.Success;
		}

		public Result SetInvitesAllowed(ref SessionModificationSetInvitesAllowedOptions options)
		{
			return Result.Success;
		}

		public Result SetJoinInProgressAllowed(ref SessionModificationSetJoinInProgressAllowedOptions options)
		{
			return Result.Success;
		}

		public Result SetMaxPlayers(ref SessionModificationSetMaxPlayersOptions options)
		{
			return Result.Success;
		}

		public Result SetPermissionLevel(ref SessionModificationSetPermissionLevelOptions options)
		{
			return Result.Success;
		}
	}
}
