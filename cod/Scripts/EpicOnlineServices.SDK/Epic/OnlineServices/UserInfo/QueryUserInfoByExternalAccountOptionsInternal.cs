using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct QueryUserInfoByExternalAccountOptionsInternal : ISettable<QueryUserInfoByExternalAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ExternalAccountId;

		private ExternalAccountType m_AccountType;

		public void Set(ref QueryUserInfoByExternalAccountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
