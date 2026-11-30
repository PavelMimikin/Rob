using System;

namespace Epic.OnlineServices.Friends
{
	internal struct GetBlockedUsersCountOptionsInternal : ISettable<GetBlockedUsersCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetBlockedUsersCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
