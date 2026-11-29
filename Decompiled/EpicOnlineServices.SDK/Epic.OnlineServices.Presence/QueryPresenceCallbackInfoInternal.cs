using System;

namespace Epic.OnlineServices.Presence;

internal struct QueryPresenceCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPresenceCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LocalUserId;

	private IntPtr m_TargetUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out QueryPresenceCallbackInfo other)
	{
		other = default;
	}
}
