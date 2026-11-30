using System;

namespace Epic.OnlineServices.Friends
{
	internal struct QueryFriendsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFriendsCallbackInfo>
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

		public void Get(out QueryFriendsCallbackInfo other)
		{
			other = default(QueryFriendsCallbackInfo);
		}
	}
}
