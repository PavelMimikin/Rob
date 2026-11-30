using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct GetInviteIdByIndexOptionsInternal : ISettable<GetInviteIdByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_Index;

		public void Set(ref GetInviteIdByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
