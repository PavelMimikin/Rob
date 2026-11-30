using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct CopyBestDisplayNameOptionsInternal : ISettable<CopyBestDisplayNameOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref CopyBestDisplayNameOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
