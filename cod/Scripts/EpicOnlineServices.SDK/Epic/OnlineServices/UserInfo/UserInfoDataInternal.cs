using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct UserInfoDataInternal : IGettable<UserInfoData>
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_Country;

		private IntPtr m_DisplayName;

		private IntPtr m_PreferredLanguage;

		private IntPtr m_Nickname;

		private IntPtr m_DisplayNameSanitized;

		public void Get(out UserInfoData other)
		{
			other = default(UserInfoData);
		}
	}
}
