using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferImageInfoByIndexOptions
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

		public uint ImageInfoIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
