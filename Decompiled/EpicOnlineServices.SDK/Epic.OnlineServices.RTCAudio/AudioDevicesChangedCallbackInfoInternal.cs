using System;

namespace Epic.OnlineServices.RTCAudio;

internal struct AudioDevicesChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioDevicesChangedCallbackInfo>
{
	private IntPtr m_ClientData;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out AudioDevicesChangedCallbackInfo other)
	{
		other = default;
	}
}
