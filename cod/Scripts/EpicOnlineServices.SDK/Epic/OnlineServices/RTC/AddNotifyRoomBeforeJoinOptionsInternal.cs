using System;

namespace Epic.OnlineServices.RTC
{
	internal struct AddNotifyRoomBeforeJoinOptionsInternal : ISettable<AddNotifyRoomBeforeJoinOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref AddNotifyRoomBeforeJoinOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
