using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct JoinLobbyAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private ulong m_UiEventId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out JoinLobbyAcceptedCallbackInfo other)
		{
			other = default(JoinLobbyAcceptedCallbackInfo);
		}
	}
}
