using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct QueryUserInfoByDisplayNameOptionsInternal : ISettable<QueryUserInfoByDisplayNameOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_DisplayName;

		public void Set(ref QueryUserInfoByDisplayNameOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
