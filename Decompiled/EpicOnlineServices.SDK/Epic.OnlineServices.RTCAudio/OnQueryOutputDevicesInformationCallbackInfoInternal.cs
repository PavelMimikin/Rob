using System;

namespace Epic.OnlineServices.RTCAudio;

internal struct OnQueryOutputDevicesInformationCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryOutputDevicesInformationCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out OnQueryOutputDevicesInformationCallbackInfo other)
	{
		other = default;
	}
}
