using System;

namespace Epic.OnlineServices.UI;

internal struct OnShowReportPlayerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnShowReportPlayerCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LocalUserId;

	private IntPtr m_TargetUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out OnShowReportPlayerCallbackInfo other)
	{
		other = default;
	}
}
