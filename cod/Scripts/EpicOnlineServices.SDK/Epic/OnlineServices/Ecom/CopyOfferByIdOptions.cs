using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferByIdOptions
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
	}
}
