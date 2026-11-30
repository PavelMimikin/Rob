using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct CopyExternalUserInfoByAccountIdOptionsInternal : ISettable<CopyExternalUserInfoByAccountIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private IntPtr m_AccountId;

		public void Set(ref CopyExternalUserInfoByAccountIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
