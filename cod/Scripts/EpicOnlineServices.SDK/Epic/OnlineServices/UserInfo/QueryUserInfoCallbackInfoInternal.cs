using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct QueryUserInfoCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryUserInfoCallbackInfo other)
		{
			other = default(QueryUserInfoCallbackInfo);
		}
	}
}
