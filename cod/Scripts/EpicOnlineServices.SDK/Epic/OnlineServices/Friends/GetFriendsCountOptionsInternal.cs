using System;

namespace Epic.OnlineServices.Friends
{
	internal struct GetFriendsCountOptionsInternal : ISettable<GetFriendsCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetFriendsCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
