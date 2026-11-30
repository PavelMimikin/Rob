using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct OnClientIntegrityViolatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientIntegrityViolatedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private AntiCheatClientViolationType m_ViolationType;

		private IntPtr m_ViolationMessage;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnClientIntegrityViolatedCallbackInfo other)
		{
			other = default(OnClientIntegrityViolatedCallbackInfo);
		}
	}
}
