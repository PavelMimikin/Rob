using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	internal struct UserPreLogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserPreLogoutCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private IntPtr m_AccountId;

		private IntPtr m_ProductUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UserPreLogoutCallbackInfo other)
		{
			other = default(UserPreLogoutCallbackInfo);
		}
	}
}
