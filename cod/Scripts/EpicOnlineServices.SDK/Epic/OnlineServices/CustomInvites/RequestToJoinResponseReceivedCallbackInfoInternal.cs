using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct RequestToJoinResponseReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinResponseReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_FromUserId;

		private IntPtr m_ToUserId;

		private RequestToJoinResponse m_Response;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out RequestToJoinResponseReceivedCallbackInfo other)
		{
			other = default(RequestToJoinResponseReceivedCallbackInfo);
		}
	}
}
