using System;

namespace Epic.OnlineServices.Presence
{
	internal struct DataRecordInternal : IGettable<DataRecord>, ISettable<DataRecord>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private IntPtr m_Value;

		public void Get(out DataRecord other)
		{
			other = default(DataRecord);
		}

		public void Set(ref DataRecord other)
		{
		}

		public void Dispose()
		{
		}
	}
}
