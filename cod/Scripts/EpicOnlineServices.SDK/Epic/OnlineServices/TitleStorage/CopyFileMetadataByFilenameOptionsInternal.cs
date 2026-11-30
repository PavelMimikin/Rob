using System;

namespace Epic.OnlineServices.TitleStorage
{
	internal struct CopyFileMetadataByFilenameOptionsInternal : ISettable<CopyFileMetadataByFilenameOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		public void Set(ref CopyFileMetadataByFilenameOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
