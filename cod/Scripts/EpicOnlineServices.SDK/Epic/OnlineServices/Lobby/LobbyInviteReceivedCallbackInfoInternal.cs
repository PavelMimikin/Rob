using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_InviteId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LobbyInviteReceivedCallbackInfo other)
		{
			other = default(LobbyInviteReceivedCallbackInfo);
		}
	}
}
