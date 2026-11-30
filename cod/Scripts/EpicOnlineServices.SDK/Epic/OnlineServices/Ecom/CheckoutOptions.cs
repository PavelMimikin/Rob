using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CheckoutOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String OverrideCatalogNamespace
		{
			[IsReadOnly]
			get;
			set; }

		public CheckoutEntry[] Entries
		{
			[IsReadOnly]
			get;
			set; }

		public CheckoutOrientation PreferredOrientation
		{
			[IsReadOnly]
			get;
			set; }
	}
}
