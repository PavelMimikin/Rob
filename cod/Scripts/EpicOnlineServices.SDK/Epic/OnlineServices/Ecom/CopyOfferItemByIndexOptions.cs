using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferItemByIndexOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String OfferId
		{
			[IsReadOnly]
			get;
			set; }

		public uint ItemIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
