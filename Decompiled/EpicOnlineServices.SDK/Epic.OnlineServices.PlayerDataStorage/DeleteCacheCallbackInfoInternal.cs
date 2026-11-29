using System;

namespace Epic.OnlineServices.PlayerDataStorage;

internal struct DeleteCacheCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteCacheCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LocalUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out DeleteCacheCallbackInfo other)
	{
		other = default;
	}
}
