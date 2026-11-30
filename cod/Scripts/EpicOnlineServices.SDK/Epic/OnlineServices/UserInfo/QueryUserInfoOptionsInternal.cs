using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct QueryUserInfoOptionsInternal : ISettable<QueryUserInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref QueryUserInfoOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
