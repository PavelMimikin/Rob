using System;

namespace Epic.OnlineServices.Connect
{
	internal struct QueryExternalAccountMappingsOptionsInternal : ISettable<QueryExternalAccountMappingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private ExternalAccountType m_AccountIdType;

		private IntPtr m_ExternalAccountIds;

		private uint m_ExternalAccountIdCount;

		public void Set(ref QueryExternalAccountMappingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
