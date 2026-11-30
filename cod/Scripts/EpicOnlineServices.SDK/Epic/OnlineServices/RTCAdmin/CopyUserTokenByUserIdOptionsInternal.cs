using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct CopyUserTokenByUserIdOptionsInternal : ISettable<CopyUserTokenByUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_QueryId;

		public void Set(ref CopyUserTokenByUserIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
