using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_InviteId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private IntPtr m_LobbyId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LobbyInviteAcceptedCallbackInfo other)
		{
			other = default(LobbyInviteAcceptedCallbackInfo);
		}
	}
}
