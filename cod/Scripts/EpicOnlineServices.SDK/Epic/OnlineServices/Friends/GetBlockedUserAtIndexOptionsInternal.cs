using System;

namespace Epic.OnlineServices.Friends
{
	internal struct GetBlockedUserAtIndexOptionsInternal : ISettable<GetBlockedUserAtIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private int m_Index;

		public void Set(ref GetBlockedUserAtIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
