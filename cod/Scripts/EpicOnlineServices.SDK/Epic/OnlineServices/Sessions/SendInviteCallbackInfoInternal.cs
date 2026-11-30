using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SendInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendInviteCallbackInfo>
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

		public void Get(out SendInviteCallbackInfo other)
		{
			other = default(SendInviteCallbackInfo);
		}
	}
}
