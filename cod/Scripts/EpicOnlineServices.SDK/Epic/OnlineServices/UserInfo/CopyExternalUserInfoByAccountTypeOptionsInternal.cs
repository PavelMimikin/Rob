using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct CopyExternalUserInfoByAccountTypeOptionsInternal : ISettable<CopyExternalUserInfoByAccountTypeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private ExternalAccountType m_AccountType;

		public void Set(ref CopyExternalUserInfoByAccountTypeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
