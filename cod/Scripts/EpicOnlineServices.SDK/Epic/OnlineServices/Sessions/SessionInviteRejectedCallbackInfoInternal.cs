using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteRejectedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_InviteId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private IntPtr m_SessionId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SessionInviteRejectedCallbackInfo other)
		{
			other = default(SessionInviteRejectedCallbackInfo);
		}
	}
}
