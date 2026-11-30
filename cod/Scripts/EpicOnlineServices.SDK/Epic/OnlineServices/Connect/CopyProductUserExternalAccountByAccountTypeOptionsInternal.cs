using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CopyProductUserExternalAccountByAccountTypeOptionsInternal : ISettable<CopyProductUserExternalAccountByAccountTypeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private ExternalAccountType m_AccountIdType;

		public void Set(ref CopyProductUserExternalAccountByAccountTypeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
