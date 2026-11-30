using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct BestDisplayNameInternal : IGettable<BestDisplayName>
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_DisplayName;

		private IntPtr m_DisplayNameSanitized;

		private IntPtr m_Nickname;

		private uint m_PlatformType;

		public void Get(out BestDisplayName other)
		{
			other = default(BestDisplayName);
		}
	}
}
