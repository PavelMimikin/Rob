using System;

namespace Epic.OnlineServices.UI;

internal struct OnScreenKeyboardRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnScreenKeyboardRequestedCallbackInfo>
{
	private IntPtr m_ClientData;

	private OnScreenKeyboardType m_Type;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out OnScreenKeyboardRequestedCallbackInfo other)
	{
		other = default;
	}
}
