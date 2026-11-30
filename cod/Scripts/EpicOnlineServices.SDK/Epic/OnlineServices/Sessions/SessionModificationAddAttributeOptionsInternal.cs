using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationAddAttributeOptionsInternal : ISettable<SessionModificationAddAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionAttribute;

		private SessionAttributeAdvertisementType m_AdvertisementType;

		public void Set(ref SessionModificationAddAttributeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
