using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct GetExternalUserInfoCountOptionsInternal : ISettable<GetExternalUserInfoCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref GetExternalUserInfoCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
