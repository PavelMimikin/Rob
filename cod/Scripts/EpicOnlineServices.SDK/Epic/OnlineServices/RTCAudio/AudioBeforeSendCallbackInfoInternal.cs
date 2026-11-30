using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioBeforeSendCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeSendCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_Buffer;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out AudioBeforeSendCallbackInfo other)
		{
			other = default(AudioBeforeSendCallbackInfo);
		}
	}
}
