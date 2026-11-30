using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetEntitlementsCountOptionsInternal : ISettable<GetEntitlementsCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetEntitlementsCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
