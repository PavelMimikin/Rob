using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct OnRequestToJoinAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnRequestToJoinAcceptedCallbackInfo other)
		{
			other = default(OnRequestToJoinAcceptedCallbackInfo);
		}
	}
}
