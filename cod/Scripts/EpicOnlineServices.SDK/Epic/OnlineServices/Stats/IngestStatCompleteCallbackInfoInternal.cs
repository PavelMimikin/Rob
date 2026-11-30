using System;

namespace Epic.OnlineServices.Stats
{
	internal struct IngestStatCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<IngestStatCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out IngestStatCompleteCallbackInfo other)
		{
			other = default(IngestStatCompleteCallbackInfo);
		}
	}
}
