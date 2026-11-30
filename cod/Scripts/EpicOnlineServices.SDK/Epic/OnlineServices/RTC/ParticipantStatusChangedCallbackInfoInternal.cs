using System;

namespace Epic.OnlineServices.RTC
{
	internal struct ParticipantStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantStatusChangedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private RTCParticipantStatus m_ParticipantStatus;

		private uint m_ParticipantMetadataCount;

		private IntPtr m_ParticipantMetadata;

		private int m_ParticipantInBlocklist;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out ParticipantStatusChangedCallbackInfo other)
		{
			other = default(ParticipantStatusChangedCallbackInfo);
		}
	}
}
