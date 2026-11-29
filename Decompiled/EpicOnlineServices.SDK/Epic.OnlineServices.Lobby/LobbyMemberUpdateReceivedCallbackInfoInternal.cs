using System;

namespace Epic.OnlineServices.Lobby;

internal struct LobbyMemberUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberUpdateReceivedCallbackInfo>
{
	private IntPtr m_ClientData;

	private IntPtr m_LobbyId;

	private IntPtr m_TargetUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out LobbyMemberUpdateReceivedCallbackInfo other)
	{
		other = default;
	}
}
