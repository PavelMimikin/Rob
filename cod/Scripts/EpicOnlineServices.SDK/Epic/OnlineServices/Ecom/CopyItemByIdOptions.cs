using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyItemByIdOptions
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
