using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CopyProductUserInfoOptionsInternal : ISettable<CopyProductUserInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref CopyProductUserInfoOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
