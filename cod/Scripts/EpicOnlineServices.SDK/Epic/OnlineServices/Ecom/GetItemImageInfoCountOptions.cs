using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetItemImageInfoCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ItemId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
