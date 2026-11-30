using System;

namespace Epic.OnlineServices.Reports
{
	internal struct SendPlayerBehaviorReportCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendPlayerBehaviorReportCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SendPlayerBehaviorReportCompleteCallbackInfo other)
		{
			other = default(SendPlayerBehaviorReportCompleteCallbackInfo);
		}
	}
}
