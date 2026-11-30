using System;

namespace Epic.OnlineServices.UI
{
	internal struct GetFriendsExclusiveInputOptionsInternal : ISettable<GetFriendsExclusiveInputOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetFriendsExclusiveInputOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
