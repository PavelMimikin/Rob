using System;

namespace Epic.OnlineServices.Lobby;

internal struct HardMuteMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<HardMuteMemberCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LobbyId;

	private IntPtr m_TargetUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out HardMuteMemberCallbackInfo other)
	{
		other = default;
	}
}
