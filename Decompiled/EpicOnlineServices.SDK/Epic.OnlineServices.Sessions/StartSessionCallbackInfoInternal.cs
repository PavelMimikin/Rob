using System;

namespace Epic.OnlineServices.Sessions;

internal struct StartSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<StartSessionCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out StartSessionCallbackInfo other)
	{
		other = default;
	}
}
