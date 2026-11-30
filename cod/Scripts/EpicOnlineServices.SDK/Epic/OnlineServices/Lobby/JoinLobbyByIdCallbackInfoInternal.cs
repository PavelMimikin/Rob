using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct JoinLobbyByIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyByIdCallbackInfo>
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

		public void Get(out JoinLobbyByIdCallbackInfo other)
		{
			other = default(JoinLobbyByIdCallbackInfo);
		}
	}
}
