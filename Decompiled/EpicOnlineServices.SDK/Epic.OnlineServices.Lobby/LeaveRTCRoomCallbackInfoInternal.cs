using System;

namespace Epic.OnlineServices.Lobby;

internal struct LeaveRTCRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveRTCRoomCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LobbyId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out LeaveRTCRoomCallbackInfo other)
	{
		other = default;
	}
}
