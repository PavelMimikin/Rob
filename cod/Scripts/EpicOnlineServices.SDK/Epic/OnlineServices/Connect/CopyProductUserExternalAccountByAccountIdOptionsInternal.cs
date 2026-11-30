using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CopyProductUserExternalAccountByAccountIdOptionsInternal : ISettable<CopyProductUserExternalAccountByAccountIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private IntPtr m_AccountId;

		public void Set(ref CopyProductUserExternalAccountByAccountIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
