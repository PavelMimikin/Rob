using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct OnMessageToServerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToServerCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_MessageData;

		private uint m_MessageDataSizeBytes;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnMessageToServerCallbackInfo other)
		{
			other = default(OnMessageToServerCallbackInfo);
		}
	}
}
