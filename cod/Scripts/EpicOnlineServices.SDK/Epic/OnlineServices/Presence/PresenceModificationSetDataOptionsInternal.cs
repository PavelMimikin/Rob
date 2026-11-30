using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceModificationSetDataOptionsInternal : ISettable<PresenceModificationSetDataOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_RecordsCount;

		private IntPtr m_Records;

		public void Set(ref PresenceModificationSetDataOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
