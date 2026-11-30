using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage
{
	public struct QueryFileOptions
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
	}
}
