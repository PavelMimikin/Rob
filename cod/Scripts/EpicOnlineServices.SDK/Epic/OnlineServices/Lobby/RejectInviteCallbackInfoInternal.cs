using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct RejectInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectInviteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_InviteId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out RejectInviteCallbackInfo other)
		{
			other = default(RejectInviteCallbackInfo);
		}
	}
}
