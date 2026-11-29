using System;

namespace Epic.OnlineServices.Auth;

internal struct VerifyUserAuthCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyUserAuthCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out VerifyUserAuthCallbackInfo other)
	{
		other = default;
	}
}
