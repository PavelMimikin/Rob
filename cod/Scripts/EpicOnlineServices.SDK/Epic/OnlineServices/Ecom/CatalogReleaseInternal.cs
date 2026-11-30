using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CatalogReleaseInternal : IGettable<CatalogRelease>
	{
		private int m_ApiVersion;

		private uint m_CompatibleAppIdCount;

		private IntPtr m_CompatibleAppIds;

		private uint m_CompatiblePlatformCount;

		private IntPtr m_CompatiblePlatforms;

		private IntPtr m_ReleaseNote;

		public void Get(out CatalogRelease other)
		{
			other = default(CatalogRelease);
		}
	}
}
