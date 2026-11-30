using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct SetParticipantHardMuteCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SetParticipantHardMuteCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SetParticipantHardMuteCompleteCallbackInfo other)
		{
			other = default(SetParticipantHardMuteCompleteCallbackInfo);
		}
	}
}
