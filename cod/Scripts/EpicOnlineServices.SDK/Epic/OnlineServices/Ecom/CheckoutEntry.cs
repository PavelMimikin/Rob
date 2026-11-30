using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CheckoutEntry
	{
		public Utf8String OfferId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
