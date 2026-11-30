using System;

namespace Epic.OnlineServices.Connect
{
	public sealed class ConnectInterface : Handle
	{
		public const int ADDNOTIFYAUTHEXPIRATION_API_LATEST = 1;

		public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

		public const int COPYIDTOKEN_API_LATEST = 1;

		public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTID_API_LATEST = 1;

		public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTTYPE_API_LATEST = 1;

		public const int COPYPRODUCTUSEREXTERNALACCOUNTBYINDEX_API_LATEST = 1;

		public const int COPYPRODUCTUSERINFO_API_LATEST = 1;

		public const int CREATEDEVICEID_API_LATEST = 1;

		public const int CREATEDEVICEID_DEVICEMODEL_MAX_LENGTH = 64;

		public const int CREATEUSER_API_LATEST = 1;

		public const int CREDENTIALS_API_LATEST = 1;

		public const int DELETEDEVICEID_API_LATEST = 1;

		public const int EXTERNALACCOUNTINFO_API_LATEST = 1;

		public const int EXTERNAL_ACCOUNT_ID_MAX_LENGTH = 256;

		public const int GETEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

		public const int GETEXTERNALACCOUNTMAPPING_API_LATEST = 1;

		public const int GETPRODUCTUSEREXTERNALACCOUNTCOUNT_API_LATEST = 1;

		public const int GETPRODUCTUSERIDMAPPING_API_LATEST = 1;

		public const int IDTOKEN_API_LATEST = 1;

		public const int LINKACCOUNT_API_LATEST = 1;

		public const int LOGIN_API_LATEST = 2;

		public const int LOGOUT_API_LATEST = 1;

		public const int QUERYEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

		public const int QUERYEXTERNALACCOUNTMAPPINGS_MAX_ACCOUNT_IDS = 128;

		public const int QUERYPRODUCTUSERIDMAPPINGS_API_LATEST = 2;

		public const int TIME_UNDEFINED = -1;

		public const int TRANSFERDEVICEIDACCOUNT_API_LATEST = 1;

		public const int UNLINKACCOUNT_API_LATEST = 1;

		public const int USERLOGININFO_API_LATEST = 2;

		public const int USERLOGININFO_DISPLAYNAME_MAX_LENGTH = 32;

		public const int VERIFYIDTOKEN_API_LATEST = 1;

		public ConnectInterface()
		{
		}

		public ConnectInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyAuthExpiration(ref AddNotifyAuthExpirationOptions options, object clientData, OnAuthExpirationCallback notification)
		{
			return 0uL;
		}

		public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
		{
			return 0uL;
		}

		public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
		{
			outIdToken = null;
			return Result.Success;
		}

		public Result CopyProductUserExternalAccountByAccountId(ref CopyProductUserExternalAccountByAccountIdOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			outExternalAccountInfo = null;
			return Result.Success;
		}

		public Result CopyProductUserExternalAccountByAccountType(ref CopyProductUserExternalAccountByAccountTypeOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			outExternalAccountInfo = null;
			return Result.Success;
		}

		public Result CopyProductUserExternalAccountByIndex(ref CopyProductUserExternalAccountByIndexOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			outExternalAccountInfo = null;
			return Result.Success;
		}

		public Result CopyProductUserInfo(ref CopyProductUserInfoOptions options, out ExternalAccountInfo? outExternalAccountInfo)
		{
			outExternalAccountInfo = null;
			return Result.Success;
		}

		public void CreateDeviceId(ref CreateDeviceIdOptions options, object clientData, OnCreateDeviceIdCallback completionDelegate)
		{
		}

		public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
		{
		}

		public void DeleteDeviceId(ref DeleteDeviceIdOptions options, object clientData, OnDeleteDeviceIdCallback completionDelegate)
		{
		}

		public ProductUserId GetExternalAccountMapping(ref GetExternalAccountMappingsOptions options)
		{
			return null;
		}

		public ProductUserId GetLoggedInUserByIndex(int index)
		{
			return null;
		}

		public int GetLoggedInUsersCount()
		{
			return 0;
		}

		public LoginStatus GetLoginStatus(ProductUserId localUserId)
		{
			return LoginStatus.NotLoggedIn;
		}

		public uint GetProductUserExternalAccountCount(ref GetProductUserExternalAccountCountOptions options)
		{
			return 0u;
		}

		public Result GetProductUserIdMapping(ref GetProductUserIdMappingOptions options, out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
		{
		}

		public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
		{
		}

		public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
		{
		}

		public void QueryExternalAccountMappings(ref QueryExternalAccountMappingsOptions options, object clientData, OnQueryExternalAccountMappingsCallback completionDelegate)
		{
		}

		public void QueryProductUserIdMappings(ref QueryProductUserIdMappingsOptions options, object clientData, OnQueryProductUserIdMappingsCallback completionDelegate)
		{
		}

		public void RemoveNotifyAuthExpiration(ulong inId)
		{
		}

		public void RemoveNotifyLoginStatusChanged(ulong inId)
		{
		}

		public void TransferDeviceIdAccount(ref TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate)
		{
		}

		public void UnlinkAccount(ref UnlinkAccountOptions options, object clientData, OnUnlinkAccountCallback completionDelegate)
		{
		}

		public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
		{
		}
	}
}
