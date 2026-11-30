using System;

namespace Epic.OnlineServices.UI
{
	internal struct ShowFriendsCallbackInfoInternal : ICallbackInfoInternal, IGettable<ShowFriendsCallbackInfo>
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

		public void Get(out ShowFriendsCallbackInfo other)
		{
			other = default(ShowFriendsCallbackInfo);
		}
	}
}
