using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct OnUnregisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnregisterPlatformUserCallbackInfo>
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

		public void Get(out OnUnregisterPlatformUserCallbackInfo other)
		{
			other = default(OnUnregisterPlatformUserCallbackInfo);
		}
	}
}
