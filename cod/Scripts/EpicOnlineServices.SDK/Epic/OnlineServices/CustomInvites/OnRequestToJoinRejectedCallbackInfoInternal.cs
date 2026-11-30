using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct OnRequestToJoinRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinRejectedCallbackInfo>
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

		public void Get(out OnRequestToJoinRejectedCallbackInfo other)
		{
			other = default(OnRequestToJoinRejectedCallbackInfo);
		}
	}
}
