using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CatalogItemInternal : IGettable<CatalogItem>
	{
		private int m_ApiVersion;

		private IntPtr m_CatalogNamespace;

		private IntPtr m_Id;

		private IntPtr m_EntitlementName;

		private IntPtr m_TitleText;

		private IntPtr m_DescriptionText;

		private IntPtr m_LongDescriptionText;

		private IntPtr m_TechnicalDetailsText;

		private IntPtr m_DeveloperText;

		private EcomItemType m_ItemType;

		private long m_EntitlementEndTimestamp;

		public void Get(out CatalogItem other)
		{
			other = default(CatalogItem);
		}
	}
}
