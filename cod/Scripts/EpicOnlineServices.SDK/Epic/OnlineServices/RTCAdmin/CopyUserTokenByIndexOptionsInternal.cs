using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct CopyUserTokenByIndexOptionsInternal : ISettable<CopyUserTokenByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_UserTokenIndex;

		private uint m_QueryId;

		public void Set(ref CopyUserTokenByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
