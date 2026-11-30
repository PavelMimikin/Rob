using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private int m_Speaking;

		private RTCAudioStatus m_AudioStatus;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out ParticipantUpdatedCallbackInfo other)
		{
			other = default(ParticipantUpdatedCallbackInfo);
		}
	}
}
