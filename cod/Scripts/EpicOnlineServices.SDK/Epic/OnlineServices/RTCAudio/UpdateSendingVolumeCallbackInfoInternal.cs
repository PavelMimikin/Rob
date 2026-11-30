using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateSendingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingVolumeCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private float m_Volume;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UpdateSendingVolumeCallbackInfo other)
		{
			other = default(UpdateSendingVolumeCallbackInfo);
		}
	}
}
