using System;

namespace Epic.OnlineServices.Connect
{
	internal struct GetExternalAccountMappingsOptionsInternal : ISettable<GetExternalAccountMappingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private ExternalAccountType m_AccountIdType;

		private IntPtr m_TargetExternalUserId;

		public void Set(ref GetExternalAccountMappingsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
