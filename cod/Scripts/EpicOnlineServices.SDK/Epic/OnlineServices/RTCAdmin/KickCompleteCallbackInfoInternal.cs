using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct KickCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<KickCompleteCallbackInfo>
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

		public void Get(out KickCompleteCallbackInfo other)
		{
			other = default(KickCompleteCallbackInfo);
		}
	}
}
