using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct UpdateLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateLobbyCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UpdateLobbyCallbackInfo other)
		{
			other = default(UpdateLobbyCallbackInfo);
		}
	}
}
