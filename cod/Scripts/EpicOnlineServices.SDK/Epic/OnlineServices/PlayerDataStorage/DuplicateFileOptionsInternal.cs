using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct DuplicateFileOptionsInternal : ISettable<DuplicateFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SourceFilename;

		private IntPtr m_DestinationFilename;

		public void Set(ref DuplicateFileOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
