using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOffersOptions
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
	}
}
