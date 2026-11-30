using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyMemberStatusReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberStatusReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		private IntPtr m_TargetUserId;

		private LobbyMemberStatus m_CurrentStatus;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LobbyMemberStatusReceivedCallbackInfo other)
		{
			other = default(LobbyMemberStatusReceivedCallbackInfo);
		}
	}
}
