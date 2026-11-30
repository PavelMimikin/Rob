using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct ReadFileOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Filename
		{
			[IsReadOnly]
			get;
			set; }

		public uint ReadChunkLengthBytes
		{
			[IsReadOnly]
			get;
			set; }

		public OnReadFileDataCallback ReadFileDataCallback
		{
			[IsReadOnly]
			get;
			set; }

		public OnFileTransferProgressCallback FileTransferProgressCallback
		{
			[IsReadOnly]
			get;
			set; }
	}
}
