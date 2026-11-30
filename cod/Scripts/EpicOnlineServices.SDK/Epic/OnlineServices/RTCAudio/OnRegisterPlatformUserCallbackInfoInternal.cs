using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct OnRegisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRegisterPlatformUserCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_PlatformUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnRegisterPlatformUserCallbackInfo other)
		{
			other = default(OnRegisterPlatformUserCallbackInfo);
		}
	}
}
