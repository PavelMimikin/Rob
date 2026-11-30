using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateParticipantVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateParticipantVolumeCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private float m_Volume;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UpdateParticipantVolumeCallbackInfo other)
		{
			other = default(UpdateParticipantVolumeCallbackInfo);
		}
	}
}
