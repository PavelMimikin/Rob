using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOwnershipOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] CatalogItemIds
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CatalogNamespace
		{
			[IsReadOnly]
			get;
			set; }
	}
}
