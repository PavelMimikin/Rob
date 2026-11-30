using System;

namespace Epic.OnlineServices.RTC
{
	internal struct AddNotifyDisconnectedOptionsInternal : ISettable<AddNotifyDisconnectedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyDisconnectedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
