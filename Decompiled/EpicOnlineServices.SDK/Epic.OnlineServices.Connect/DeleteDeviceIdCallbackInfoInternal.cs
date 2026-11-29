using System;

namespace Epic.OnlineServices.Connect;

internal struct DeleteDeviceIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteDeviceIdCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out DeleteDeviceIdCallbackInfo other)
	{
		other = default;
	}
}
