using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct AddProgressionOptionsInternal : ISettable<AddProgressionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_SnapshotId;

		private IntPtr m_Key;

		private IntPtr m_Value;

		public void Set(ref AddProgressionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
