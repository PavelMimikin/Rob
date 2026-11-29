using System;

namespace Epic.OnlineServices.Mods;

internal struct UpdateModCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateModCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_LocalUserId;

	private IntPtr m_ClientData;

	private IntPtr m_Mod;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out UpdateModCallbackInfo other)
	{
		other = default;
	}
}
