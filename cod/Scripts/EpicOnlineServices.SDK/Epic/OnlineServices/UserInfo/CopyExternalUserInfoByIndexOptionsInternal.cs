using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct CopyExternalUserInfoByIndexOptionsInternal : ISettable<CopyExternalUserInfoByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private uint m_Index;

		public void Set(ref CopyExternalUserInfoByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
