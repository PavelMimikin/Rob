using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct FileMetadata
	{
		public uint FileSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String MD5Hash
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Filename
		{
			[IsReadOnly]
			get;
			set; }

		public DateTimeOffset? LastModifiedTime
		{
			[IsReadOnly]
			get;
			set; }

		public uint UnencryptedDataSizeBytes
		{
			[IsReadOnly]
			get;
			set; }
	}
}
