using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct OnClientActionRequiredCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientActionRequiredCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientAction m_ClientAction;

		private AntiCheatCommonClientActionReason m_ActionReasonCode;

		private IntPtr m_ActionReasonDetailsString;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnClientActionRequiredCallbackInfo other)
		{
			other = default(OnClientActionRequiredCallbackInfo);
		}
	}
}
