using System;

namespace Epic.OnlineServices.Connect
{
	internal struct ExternalAccountInfoInternal : IGettable<ExternalAccountInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_ProductUserId;

		private IntPtr m_DisplayName;

		private IntPtr m_AccountId;

		private ExternalAccountType m_AccountIdType;

		private long m_LastLoginTime;

		public void Get(out ExternalAccountInfo other)
		{
			other = default(ExternalAccountInfo);
		}
	}
}
