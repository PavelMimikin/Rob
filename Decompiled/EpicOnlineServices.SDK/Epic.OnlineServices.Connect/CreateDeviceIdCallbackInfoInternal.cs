using System;

namespace Epic.OnlineServices.Connect;

internal struct CreateDeviceIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateDeviceIdCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out CreateDeviceIdCallbackInfo other)
	{
		other = default;
	}
}
