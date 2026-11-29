using System;

namespace Epic.OnlineServices.RTCAudio;

internal struct AudioInputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioInputStateCallbackInfo>
{
	private IntPtr m_ClientData;

	private IntPtr m_LocalUserId;

	private IntPtr m_RoomName;

	private RTCAudioInputStatus m_Status;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out AudioInputStateCallbackInfo other)
	{
		other = default;
	}
}
