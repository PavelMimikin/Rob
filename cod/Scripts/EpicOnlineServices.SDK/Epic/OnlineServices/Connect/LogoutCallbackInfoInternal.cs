using System;

namespace Epic.OnlineServices.Connect
{
	internal struct LogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<LogoutCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LogoutCallbackInfo other)
		{
			other = default(LogoutCallbackInfo);
		}
	}
}
