using System;

namespace Epic.OnlineServices.UI
{
	internal struct GetFriendsVisibleOptionsInternal : ISettable<GetFriendsVisibleOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetFriendsVisibleOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
