using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct QueryJoinRoomTokenCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryJoinRoomTokenCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_RoomName;

		private IntPtr m_ClientBaseUrl;

		private uint m_QueryId;

		private uint m_TokenCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryJoinRoomTokenCompleteCallbackInfo other)
		{
			other = default(QueryJoinRoomTokenCompleteCallbackInfo);
		}
	}
}
