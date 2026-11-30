using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateSendingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private RTCAudioStatus m_AudioStatus;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UpdateSendingCallbackInfo other)
		{
			other = default(UpdateSendingCallbackInfo);
		}
	}
}
