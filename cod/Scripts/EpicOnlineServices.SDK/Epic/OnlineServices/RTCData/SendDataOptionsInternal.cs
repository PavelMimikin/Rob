using System;

namespace Epic.OnlineServices.RTCData
{
	internal struct SendDataOptionsInternal : ISettable<SendDataOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		public void Set(ref SendDataOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
