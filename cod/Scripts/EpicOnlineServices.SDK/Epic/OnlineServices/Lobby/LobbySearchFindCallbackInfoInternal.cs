using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchFindCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbySearchFindCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LobbySearchFindCallbackInfo other)
		{
			other = default(LobbySearchFindCallbackInfo);
		}
	}
}
