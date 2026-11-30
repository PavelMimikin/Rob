using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct ExternalUserInfoInternal : IGettable<ExternalUserInfo>
	{
		private int m_ApiVersion;

		private ExternalAccountType m_AccountType;

		private IntPtr m_AccountId;

		private IntPtr m_DisplayName;

		private IntPtr m_DisplayNameSanitized;

		public void Get(out ExternalUserInfo other)
		{
			other = default(ExternalUserInfo);
		}
	}
}
