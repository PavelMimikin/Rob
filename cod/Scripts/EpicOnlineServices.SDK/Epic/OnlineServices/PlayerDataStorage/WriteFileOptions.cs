using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct WriteFileOptions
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

		public uint ChunkLengthBytes
		{
			[IsReadOnly]
			get;
			set; }

		public OnWriteFileDataCallback WriteFileDataCallback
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
