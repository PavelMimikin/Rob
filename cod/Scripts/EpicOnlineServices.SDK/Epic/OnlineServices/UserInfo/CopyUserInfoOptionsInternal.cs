using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct CopyUserInfoOptionsInternal : ISettable<CopyUserInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref CopyUserInfoOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
