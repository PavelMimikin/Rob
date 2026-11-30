using System;

namespace Epic.OnlineServices.UI
{
	internal struct ShowFriendsOptionsInternal : ISettable<ShowFriendsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref ShowFriendsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
