using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public sealed class PlayerDataStorageInterface : Handle
	{
		public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

		public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

		public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

		public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

		public const int DELETECACHEOPTIONS_API_LATEST = 1;

		public const int DELETECACHE_API_LATEST = 1;

		public const int DELETEFILEOPTIONS_API_LATEST = 1;

		public const int DELETEFILE_API_LATEST = 1;

		public const int DUPLICATEFILEOPTIONS_API_LATEST = 1;

		public const int DUPLICATEFILE_API_LATEST = 1;

		public const int FILEMETADATA_API_LATEST = 3;

		public const int FILENAME_MAX_LENGTH_BYTES = 64;

		public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

		public const int GETFILEMETADATACOUNT_API_LATEST = 1;

		public const int QUERYFILELISTOPTIONS_API_LATEST = 2;

		public const int QUERYFILELIST_API_LATEST = 2;

		public const int QUERYFILEOPTIONS_API_LATEST = 1;

		public const int QUERYFILE_API_LATEST = 1;

		public const int READFILEOPTIONS_API_LATEST = 2;

		public const int READFILE_API_LATEST = 2;

		public const int TIME_UNDEFINED = -1;

		public const int WRITEFILEOPTIONS_API_LATEST = 2;

		public const int WRITEFILE_API_LATEST = 2;

		public PlayerDataStorageInterface()
		{
		}

		public PlayerDataStorageInterface(IntPtr innerHandle)
		{
		}

		public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
		{
			outMetadata = null;
			return Result.Success;
		}

		public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
		{
			outMetadata = null;
			return Result.Success;
		}

		public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
		{
			return Result.Success;
		}

		public void DeleteFile(ref DeleteFileOptions deleteOptions, object clientData, OnDeleteFileCompleteCallback completionCallback)
		{
		}

		public void DuplicateFile(ref DuplicateFileOptions duplicateOptions, object clientData, OnDuplicateFileCompleteCallback completionCallback)
		{
		}

		public Result GetFileMetadataCount(ref GetFileMetadataCountOptions getFileMetadataCountOptions, out int outFileMetadataCount)
		{
			outFileMetadataCount = default(int);
			return Result.Success;
		}

		public void QueryFile(ref QueryFileOptions queryFileOptions, object clientData, OnQueryFileCompleteCallback completionCallback)
		{
		}

		public void QueryFileList(ref QueryFileListOptions queryFileListOptions, object clientData, OnQueryFileListCompleteCallback completionCallback)
		{
		}

		public PlayerDataStorageFileTransferRequest ReadFile(ref ReadFileOptions readOptions, object clientData, OnReadFileCompleteCallback completionCallback)
		{
			return null;
		}

		public PlayerDataStorageFileTransferRequest WriteFile(ref WriteFileOptions writeOptions, object clientData, OnWriteFileCompleteCallback completionCallback)
		{
			return null;
		}
	}
}
