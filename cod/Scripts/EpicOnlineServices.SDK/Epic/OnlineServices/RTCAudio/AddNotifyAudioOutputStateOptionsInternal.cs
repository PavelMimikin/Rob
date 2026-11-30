using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AddNotifyAudioOutputStateOptionsInternal : ISettable<AddNotifyAudioOutputStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyAudioOutputStateOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
