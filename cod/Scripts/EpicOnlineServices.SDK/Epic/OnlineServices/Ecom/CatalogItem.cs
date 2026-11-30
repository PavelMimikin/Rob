using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CatalogItem
	{
		public Utf8String CatalogNamespace
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Id
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String EntitlementName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TitleText
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DescriptionText
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LongDescriptionText
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TechnicalDetailsText
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeveloperText
		{
			[IsReadOnly]
			get;
			set; }

		public EcomItemType ItemType
		{
			[IsReadOnly]
			get;
			set; }

		public long EntitlementEndTimestamp
		{
			[IsReadOnly]
			get;
			set; }
	}
}
