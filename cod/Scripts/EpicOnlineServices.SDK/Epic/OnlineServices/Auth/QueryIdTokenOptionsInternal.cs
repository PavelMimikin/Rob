using System;

namespace Epic.OnlineServices.Auth
{
	internal struct QueryIdTokenOptionsInternal : ISettable<QueryIdTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetAccountId;

		public void Set(ref QueryIdTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
