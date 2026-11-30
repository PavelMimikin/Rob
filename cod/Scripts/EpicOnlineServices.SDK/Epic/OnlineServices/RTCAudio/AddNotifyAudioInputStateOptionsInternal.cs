using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AddNotifyAudioInputStateOptionsInternal : ISettable<AddNotifyAudioInputStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyAudioInputStateOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
