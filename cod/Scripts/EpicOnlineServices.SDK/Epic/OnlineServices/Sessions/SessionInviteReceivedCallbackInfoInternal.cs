using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteReceivedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private IntPtr m_InviteId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SessionInviteReceivedCallbackInfo other)
		{
			other = default(SessionInviteReceivedCallbackInfo);
		}
	}
}
