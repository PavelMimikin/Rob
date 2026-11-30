using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct FileMetadataInternal : IGettable<FileMetadata>
	{
		private int m_ApiVersion;

		private uint m_FileSizeBytes;

		private IntPtr m_MD5Hash;

		private IntPtr m_Filename;

		private long m_LastModifiedTime;

		private uint m_UnencryptedDataSizeBytes;

		public void Get(out FileMetadata other)
		{
			other = default(FileMetadata);
		}
	}
}
