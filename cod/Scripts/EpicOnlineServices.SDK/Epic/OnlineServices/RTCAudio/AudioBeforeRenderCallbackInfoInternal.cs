using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioBeforeRenderCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeRenderCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_Buffer;

		private IntPtr m_ParticipantId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out AudioBeforeRenderCallbackInfo other)
		{
			other = default(AudioBeforeRenderCallbackInfo);
		}
	}
}
