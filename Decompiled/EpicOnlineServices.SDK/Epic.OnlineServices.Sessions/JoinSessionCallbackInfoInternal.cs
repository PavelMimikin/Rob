using System;

namespace Epic.OnlineServices.Sessions;

internal struct JoinSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinSessionCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out JoinSessionCallbackInfo other)
	{
		other = default;
	}
}
