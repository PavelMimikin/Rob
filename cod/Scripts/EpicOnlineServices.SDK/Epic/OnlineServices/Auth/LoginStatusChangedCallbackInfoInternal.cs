using System;

namespace Epic.OnlineServices.Auth
{
	internal struct LoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginStatusChangedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private LoginStatus m_PrevStatus;

		private LoginStatus m_CurrentStatus;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out LoginStatusChangedCallbackInfo other)
		{
			other = default(LoginStatusChangedCallbackInfo);
		}
	}
}
