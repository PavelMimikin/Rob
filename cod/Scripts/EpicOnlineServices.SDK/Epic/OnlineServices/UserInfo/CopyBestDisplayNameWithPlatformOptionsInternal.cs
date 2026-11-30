using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct CopyBestDisplayNameWithPlatformOptionsInternal : ISettable<CopyBestDisplayNameWithPlatformOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private uint m_TargetPlatformType;

		public void Set(ref CopyBestDisplayNameWithPlatformOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
