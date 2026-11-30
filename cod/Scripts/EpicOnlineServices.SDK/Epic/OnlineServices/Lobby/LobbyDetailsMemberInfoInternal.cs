using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyDetailsMemberInfoInternal : IGettable<LobbyDetailsMemberInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private uint m_Platform;

		private int m_AllowsCrossplay;

		public void Get(out LobbyDetailsMemberInfo other)
		{
			other = default(LobbyDetailsMemberInfo);
		}
	}
}
