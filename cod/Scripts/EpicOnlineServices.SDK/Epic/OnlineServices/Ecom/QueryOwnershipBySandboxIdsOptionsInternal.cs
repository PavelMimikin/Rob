using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryOwnershipBySandboxIdsOptionsInternal : ISettable<QueryOwnershipBySandboxIdsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SandboxIds;

		private uint m_SandboxIdsCount;

		public void Set(ref QueryOwnershipBySandboxIdsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
