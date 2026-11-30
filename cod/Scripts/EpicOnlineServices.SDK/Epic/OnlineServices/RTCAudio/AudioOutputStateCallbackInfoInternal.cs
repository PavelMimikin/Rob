using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioOutputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioOutputStateCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private RTCAudioOutputStatus m_Status;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out AudioOutputStateCallbackInfo other)
		{
			other = default(AudioOutputStateCallbackInfo);
		}
	}
}
