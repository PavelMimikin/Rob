using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct OnClientAuthStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientAuthStatusChangedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientAuthStatus m_ClientAuthStatus;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnClientAuthStatusChangedCallbackInfo other)
		{
			other = default(OnClientAuthStatusChangedCallbackInfo);
		}
	}
}
