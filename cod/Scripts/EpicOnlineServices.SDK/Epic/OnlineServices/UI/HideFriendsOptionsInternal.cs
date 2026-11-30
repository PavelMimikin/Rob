using System;

namespace Epic.OnlineServices.UI
{
	internal struct HideFriendsOptionsInternal : ISettable<HideFriendsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref HideFriendsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
