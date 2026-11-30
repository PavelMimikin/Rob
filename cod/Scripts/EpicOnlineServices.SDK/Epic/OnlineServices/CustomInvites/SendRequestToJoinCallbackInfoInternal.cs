using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct SendRequestToJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendRequestToJoinCallbackInfo>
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

		public void Get(out SendRequestToJoinCallbackInfo other)
		{
			other = default(SendRequestToJoinCallbackInfo);
		}
	}
}
