using System;

namespace Epic.OnlineServices.UserInfo
{
	public sealed class UserInfoInterface : Handle
	{
		public const int BESTDISPLAYNAME_API_LATEST = 1;

		public const int COPYBESTDISPLAYNAMEWITHPLATFORM_API_LATEST = 1;

		public const int COPYBESTDISPLAYNAME_API_LATEST = 1;

		public const int COPYEXTERNALUSERINFOBYACCOUNTID_API_LATEST = 1;

		public const int COPYEXTERNALUSERINFOBYACCOUNTTYPE_API_LATEST = 1;

		public const int COPYEXTERNALUSERINFOBYINDEX_API_LATEST = 1;

		public const int COPYUSERINFO_API_LATEST = 3;

		public const int EXTERNALUSERINFO_API_LATEST = 2;

		public const int GETEXTERNALUSERINFOCOUNT_API_LATEST = 1;

		public const int GETLOCALPLATFORMTYPE_API_LATEST = 1;

		public const int MAX_DISPLAYNAME_CHARACTERS = 16;

		public const int MAX_DISPLAYNAME_UTF8_LENGTH = 64;

		public const int QUERYUSERINFOBYDISPLAYNAME_API_LATEST = 1;

		public const int QUERYUSERINFOBYEXTERNALACCOUNT_API_LATEST = 1;

		public const int QUERYUSERINFO_API_LATEST = 1;

		public UserInfoInterface()
		{
		}

		public UserInfoInterface(IntPtr innerHandle)
		{
		}

		public Result CopyBestDisplayName(ref CopyBestDisplayNameOptions options, out BestDisplayName? outBestDisplayName)
		{
			outBestDisplayName = null;
			return Result.Success;
		}

		public Result CopyBestDisplayNameWithPlatform(ref CopyBestDisplayNameWithPlatformOptions options, out BestDisplayName? outBestDisplayName)
		{
			outBestDisplayName = null;
			return Result.Success;
		}

		public Result CopyExternalUserInfoByAccountId(ref CopyExternalUserInfoByAccountIdOptions options, out ExternalUserInfo? outExternalUserInfo)
		{
			outExternalUserInfo = null;
			return Result.Success;
		}

		public Result CopyExternalUserInfoByAccountType(ref CopyExternalUserInfoByAccountTypeOptions options, out ExternalUserInfo? outExternalUserInfo)
		{
			outExternalUserInfo = null;
			return Result.Success;
		}

		public Result CopyExternalUserInfoByIndex(ref CopyExternalUserInfoByIndexOptions options, out ExternalUserInfo? outExternalUserInfo)
		{
			outExternalUserInfo = null;
			return Result.Success;
		}

		public Result CopyUserInfo(ref CopyUserInfoOptions options, out UserInfoData? outUserInfo)
		{
			outUserInfo = null;
			return Result.Success;
		}

		public uint GetExternalUserInfoCount(ref GetExternalUserInfoCountOptions options)
		{
			return 0u;
		}

		public uint GetLocalPlatformType(ref GetLocalPlatformTypeOptions options)
		{
			return 0u;
		}

		public void QueryUserInfo(ref QueryUserInfoOptions options, object clientData, OnQueryUserInfoCallback completionDelegate)
		{
		}

		public void QueryUserInfoByDisplayName(ref QueryUserInfoByDisplayNameOptions options, object clientData, OnQueryUserInfoByDisplayNameCallback completionDelegate)
		{
		}

		public void QueryUserInfoByExternalAccount(ref QueryUserInfoByExternalAccountOptions options, object clientData, OnQueryUserInfoByExternalAccountCallback completionDelegate)
		{
		}
	}
}
