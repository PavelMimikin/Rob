using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryOwnershipTokenOptionsInternal : ISettable<QueryOwnershipTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_CatalogItemIds;

		private uint m_CatalogItemIdCount;

		private IntPtr m_CatalogNamespace;

		public void Set(ref QueryOwnershipTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
