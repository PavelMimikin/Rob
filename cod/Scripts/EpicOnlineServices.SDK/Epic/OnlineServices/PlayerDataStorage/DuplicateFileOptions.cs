using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct DuplicateFileOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SourceFilename
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DestinationFilename
		{
			[IsReadOnly]
			get;
			set; }
	}
}
