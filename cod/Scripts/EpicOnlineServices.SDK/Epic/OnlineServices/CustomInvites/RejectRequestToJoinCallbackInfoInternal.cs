using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct RejectRequestToJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectRequestToJoinCallbackInfo>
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

		public void Get(out RejectRequestToJoinCallbackInfo other)
		{
			other = default(RejectRequestToJoinCallbackInfo);
		}
	}
}
