using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	internal struct UserLoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserLoginStatusChangedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private IntPtr m_AccountId;

		private IntPtr m_ProductUserId;

		private LoginStatus m_PreviousLoginStatus;

		private LoginStatus m_CurrentLoginStatus;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UserLoginStatusChangedCallbackInfo other)
		{
			other = default(UserLoginStatusChangedCallbackInfo);
		}
	}
}
