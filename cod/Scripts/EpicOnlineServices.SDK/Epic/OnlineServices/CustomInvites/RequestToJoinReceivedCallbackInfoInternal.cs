using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct RequestToJoinReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_FromUserId;

		private IntPtr m_ToUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out RequestToJoinReceivedCallbackInfo other)
		{
			other = default(RequestToJoinReceivedCallbackInfo);
		}
	}
}
