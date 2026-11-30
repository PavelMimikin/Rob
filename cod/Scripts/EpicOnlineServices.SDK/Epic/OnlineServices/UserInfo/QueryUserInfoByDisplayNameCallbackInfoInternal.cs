using System;

namespace Epic.OnlineServices.UserInfo
{
	internal struct QueryUserInfoByDisplayNameCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByDisplayNameCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private IntPtr m_DisplayName;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryUserInfoByDisplayNameCallbackInfo other)
		{
			other = default(QueryUserInfoByDisplayNameCallbackInfo);
		}
	}
}
