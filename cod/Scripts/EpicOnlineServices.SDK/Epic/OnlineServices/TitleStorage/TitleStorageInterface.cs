using System;

namespace Epic.OnlineServices.TitleStorage
{
	public sealed class TitleStorageInterface : Handle
	{
		public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

		public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

		public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

		public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

		public const int DELETECACHEOPTIONS_API_LATEST = 1;

		public const int DELETECACHE_API_LATEST = 1;

		public const int FILEMETADATA_API_LATEST = 2;

		public const int FILENAME_MAX_LENGTH_BYTES = 64;

		public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

		public const int GETFILEMETADATACOUNT_API_LATEST = 1;

		public const int QUERYFILELISTOPTIONS_API_LATEST = 1;

		public const int QUERYFILELIST_API_LATEST = 1;

		public const int QUERYFILEOPTIONS_API_LATEST = 1;

		public const int QUERYFILE_API_LATEST = 1;

		public const int READFILEOPTIONS_API_LATEST = 2;

		public const int READFILE_API_LATEST = 2;

		public TitleStorageInterface()
		{
		}

		public TitleStorageInterface(IntPtr innerHandle)
		{
		}

		public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions options, out FileMetadata? outMetadata)
		{
			outMetadata = null;
			return Result.Success;
		}

		public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions options, out FileMetadata? outMetadata)
		{
			outMetadata = null;
			return Result.Success;
		}

		public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
		{
			return Result.Success;
		}

		public uint GetFileMetadataCount(ref GetFileMetadataCountOptions options)
		{
			return 0u;
		}

		public void QueryFile(ref QueryFileOptions options, object clientData, OnQueryFileCompleteCallback completionCallback)
		{
		}

		public void QueryFileList(ref QueryFileListOptions options, object clientData, OnQueryFileListCompleteCallback completionCallback)
		{
		}

		public TitleStorageFileTransferRequest ReadFile(ref ReadFileOptions options, object clientData, OnReadFileCompleteCallback completionCallback)
		{
			return null;
		}
	}
}
