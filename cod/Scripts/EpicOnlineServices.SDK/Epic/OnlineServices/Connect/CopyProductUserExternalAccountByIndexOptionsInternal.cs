using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CopyProductUserExternalAccountByIndexOptionsInternal : ISettable<CopyProductUserExternalAccountByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_ExternalAccountInfoIndex;

		public void Set(ref CopyProductUserExternalAccountByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
