using System;

namespace Epic.OnlineServices.RTCData
{
	internal struct AddNotifyDataReceivedOptionsInternal : ISettable<AddNotifyDataReceivedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyDataReceivedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
