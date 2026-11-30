using System;

namespace Epic.OnlineServices.Friends
{
	internal struct QueryFriendsOptionsInternal : ISettable<QueryFriendsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryFriendsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
