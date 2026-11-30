using System;

namespace Epic.OnlineServices.Auth
{
	internal struct QueryIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryIdTokenCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetAccountId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryIdTokenCallbackInfo other)
		{
			other = default(QueryIdTokenCallbackInfo);
		}
	}
}
