using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct QueryInvitesCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryInvitesCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryInvitesCallbackInfo other)
		{
			other = default(QueryInvitesCallbackInfo);
		}
	}
}
