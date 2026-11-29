using System;

namespace Epic.OnlineServices.Sessions;

internal struct SessionSearchFindCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionSearchFindCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out SessionSearchFindCallbackInfo other)
	{
		other = default;
	}
}
