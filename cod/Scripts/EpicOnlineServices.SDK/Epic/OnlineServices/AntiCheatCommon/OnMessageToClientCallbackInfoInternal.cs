using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct OnMessageToClientCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToClientCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_ClientHandle;

		private IntPtr m_MessageData;

		private uint m_MessageDataSizeBytes;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnMessageToClientCallbackInfo other)
		{
			other = default(OnMessageToClientCallbackInfo);
		}
	}
}
