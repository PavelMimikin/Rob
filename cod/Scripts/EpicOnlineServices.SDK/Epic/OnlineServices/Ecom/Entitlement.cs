using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct Entitlement
	{
		public Utf8String EntitlementName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String EntitlementId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CatalogItemId
		{
			[IsReadOnly]
			get;
			set; }

		public int ServerIndex
		{
			[IsReadOnly]
			get;
			set; }

		public bool Redeemed
		{
			[IsReadOnly]
			get;
			set; }

		public long EndTimestamp
		{
			[IsReadOnly]
			get;
			set; }
	}
}
