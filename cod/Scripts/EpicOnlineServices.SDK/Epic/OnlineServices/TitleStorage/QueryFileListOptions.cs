using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage
{
	public struct QueryFileListOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] ListOfTags
		{
			[IsReadOnly]
			get;
			set; }
	}
}
