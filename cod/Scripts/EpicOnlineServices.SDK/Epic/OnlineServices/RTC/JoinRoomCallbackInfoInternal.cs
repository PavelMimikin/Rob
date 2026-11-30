using System;

namespace Epic.OnlineServices.RTC
{
	internal struct JoinRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinRoomCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private uint m_RoomOptionsCount;

		private IntPtr m_RoomOptions;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out JoinRoomCallbackInfo other)
		{
			other = default(JoinRoomCallbackInfo);
		}
	}
}
