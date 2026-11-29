using System;

namespace Epic.OnlineServices.RTCAudio;

internal struct OnQueryInputDevicesInformationCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryInputDevicesInformationCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out OnQueryInputDevicesInformationCallbackInfo other)
	{
		other = default;
	}
}
