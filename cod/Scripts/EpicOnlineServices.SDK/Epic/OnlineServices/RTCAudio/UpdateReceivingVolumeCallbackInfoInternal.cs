using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateReceivingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingVolumeCallbackInfo>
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

		public void Get(out UpdateReceivingVolumeCallbackInfo other)
		{
			other = default(UpdateReceivingVolumeCallbackInfo);
		}
	}
}
