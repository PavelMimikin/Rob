using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceModificationDataRecordIdInternal : ISettable<PresenceModificationDataRecordId>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		public void Set(ref PresenceModificationDataRecordId other)
		{
		}

		public void Dispose()
		{
		}
	}
}
