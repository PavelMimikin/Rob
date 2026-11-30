using System;

namespace Epic.OnlineServices.Connect
{
	internal struct QueryProductUserIdMappingsOptionsInternal : ISettable<QueryProductUserIdMappingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private ExternalAccountType m_AccountIdType_DEPRECATED;

		private IntPtr m_ProductUserIds;

		private uint m_ProductUserIdCount;

		public void Set(ref QueryProductUserIdMappingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
