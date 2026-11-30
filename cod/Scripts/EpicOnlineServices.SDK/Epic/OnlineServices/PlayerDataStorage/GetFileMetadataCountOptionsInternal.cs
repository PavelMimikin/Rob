using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct GetFileMetadataCountOptionsInternal : ISettable<GetFileMetadataCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetFileMetadataCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
