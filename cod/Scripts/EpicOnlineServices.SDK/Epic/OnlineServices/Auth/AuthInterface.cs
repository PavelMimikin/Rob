using System;

namespace Epic.OnlineServices.Auth
{
	public sealed class AuthInterface : Handle
	{
		public const int ACCOUNTFEATURERESTRICTEDINFO_API_LATEST = 1;

		public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

		public const int COPYIDTOKEN_API_LATEST = 1;

		public const int COPYUSERAUTHTOKEN_API_LATEST = 1;

		public const int CREDENTIALS_API_LATEST = 4;

		public const int DELETEPERSISTENTAUTH_API_LATEST = 2;

		public const int IDTOKEN_API_LATEST = 1;

		public const int LINKACCOUNT_API_LATEST = 1;

		public const int LOGIN_API_LATEST = 3;

		public const int LOGOUT_API_LATEST = 1;

		public const int PINGRANTINFO_API_LATEST = 2;

		public const int QUERYIDTOKEN_API_LATEST = 1;

		public const int TOKEN_API_LATEST = 2;

		public const int VERIFYIDTOKEN_API_LATEST = 1;

		public const int VERIFYUSERAUTH_API_LATEST = 1;

		public AuthInterface()
		{
		}

		public AuthInterface(IntPtr innerHandle)
		{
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

		public Result CopyUserAuthToken(ref CopyUserAuthTokenOptions options, EpicAccountId localUserId, out Token? outUserAuthToken)
		{
			outUserAuthToken = null;
			return Result.Success;
		}

		public void DeletePersistentAuth(ref DeletePersistentAuthOptions options, object clientData, OnDeletePersistentAuthCallback completionDelegate)
		{
		}

		public EpicAccountId GetLoggedInAccountByIndex(int index)
		{
			return null;
		}

		public int GetLoggedInAccountsCount()
		{
			return 0;
		}

		public LoginStatus GetLoginStatus(EpicAccountId localUserId)
		{
			return LoginStatus.NotLoggedIn;
		}

		public EpicAccountId GetMergedAccountByIndex(EpicAccountId localUserId, uint index)
		{
			return null;
		}

		public uint GetMergedAccountsCount(EpicAccountId localUserId)
		{
			return 0u;
		}

		public Result GetSelectedAccountId(EpicAccountId localUserId, out EpicAccountId outSelectedAccountId)
		{
			outSelectedAccountId = null;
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

		public void QueryIdToken(ref QueryIdTokenOptions options, object clientData, OnQueryIdTokenCallback completionDelegate)
		{
		}

		public void RemoveNotifyLoginStatusChanged(ulong inId)
		{
		}

		public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
		{
		}

		public void VerifyUserAuth(ref VerifyUserAuthOptions options, object clientData, OnVerifyUserAuthCallback completionDelegate)
		{
		}
	}
}
