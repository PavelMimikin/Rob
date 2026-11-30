using System;

namespace Epic.OnlineServices.Friends
{
	internal struct GetFriendAtIndexOptionsInternal : ISettable<GetFriendAtIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private int m_Index;

		public void Set(ref GetFriendAtIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
