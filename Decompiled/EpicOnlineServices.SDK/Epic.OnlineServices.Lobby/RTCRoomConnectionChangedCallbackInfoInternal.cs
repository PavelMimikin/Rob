using System;

namespace Epic.OnlineServices.Lobby;

internal struct RTCRoomConnectionChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RTCRoomConnectionChangedCallbackInfo>
{
	private IntPtr m_ClientData;

	private IntPtr m_LobbyId;

	private IntPtr m_LocalUserId;

	private int m_IsConnected;

	private Result m_DisconnectReason;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out RTCRoomConnectionChangedCallbackInfo other)
	{
		other = default;
	}
}
