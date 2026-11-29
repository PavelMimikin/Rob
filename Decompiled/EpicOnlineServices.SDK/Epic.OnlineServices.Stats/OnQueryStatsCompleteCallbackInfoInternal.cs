using System;

namespace Epic.OnlineServices.Stats;

internal struct OnQueryStatsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryStatsCompleteCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LocalUserId;

	private IntPtr m_TargetUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out OnQueryStatsCompleteCallbackInfo other)
	{
		other = default;
	}
}
