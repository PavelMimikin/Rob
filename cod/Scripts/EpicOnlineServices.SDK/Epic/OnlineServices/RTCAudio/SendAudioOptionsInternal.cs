using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct SendAudioOptionsInternal : ISettable<SendAudioOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_Buffer;

		public void Set(ref SendAudioOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
