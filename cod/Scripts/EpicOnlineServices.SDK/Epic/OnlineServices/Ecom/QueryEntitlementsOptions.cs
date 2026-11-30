using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryEntitlementsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] EntitlementNames
		{
			[IsReadOnly]
			get;
			set; }

		public bool IncludeRedeemed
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
