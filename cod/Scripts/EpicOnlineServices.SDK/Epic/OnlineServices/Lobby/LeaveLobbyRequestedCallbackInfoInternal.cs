using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LeaveLobbyRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveLobbyRequestedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_LobbyId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LeaveLobbyRequestedCallbackInfo other)
		{
			other = default(LeaveLobbyRequestedCallbackInfo);
		}
	}
}
