using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyUpdateReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LobbyUpdateReceivedCallbackInfo other)
		{
			other = default(LobbyUpdateReceivedCallbackInfo);
		}
	}
}
