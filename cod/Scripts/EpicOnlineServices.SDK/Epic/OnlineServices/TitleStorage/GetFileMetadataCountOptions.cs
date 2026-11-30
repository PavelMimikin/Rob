using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage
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
