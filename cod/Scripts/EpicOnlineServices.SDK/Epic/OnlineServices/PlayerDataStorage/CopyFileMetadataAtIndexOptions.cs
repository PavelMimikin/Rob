using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct CopyFileMetadataAtIndexOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint Index
		{
			[IsReadOnly]
			get;
			set; }
	}
}
