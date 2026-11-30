using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct SandboxIdItemOwnershipInternal : IGettable<SandboxIdItemOwnership>
	{
		private IntPtr m_SandboxId;

		private IntPtr m_OwnedCatalogItemIds;

		private uint m_OwnedCatalogItemIdsCount;

		public void Get(out SandboxIdItemOwnership other)
		{
			other = default(SandboxIdItemOwnership);
		}
	}
}
