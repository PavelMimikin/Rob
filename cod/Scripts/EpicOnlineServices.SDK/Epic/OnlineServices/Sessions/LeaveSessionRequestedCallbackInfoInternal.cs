using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct LeaveSessionRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveSessionRequestedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_SessionName;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LeaveSessionRequestedCallbackInfo other)
		{
			other = default(LeaveSessionRequestedCallbackInfo);
		}
	}
}
