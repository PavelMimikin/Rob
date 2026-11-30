using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct GetFileMetadataCountOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
