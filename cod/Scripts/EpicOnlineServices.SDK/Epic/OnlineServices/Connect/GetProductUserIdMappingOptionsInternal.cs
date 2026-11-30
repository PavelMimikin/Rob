using System;

namespace Epic.OnlineServices.Connect
{
	internal struct GetProductUserIdMappingOptionsInternal : ISettable<GetProductUserIdMappingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private ExternalAccountType m_AccountIdType;

		private IntPtr m_TargetProductUserId;

		public void Set(ref GetProductUserIdMappingOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
