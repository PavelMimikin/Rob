using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_SessionId;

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

		public void Get(out SessionInviteAcceptedCallbackInfo other)
		{
			other = default(SessionInviteAcceptedCallbackInfo);
		}
	}
}
