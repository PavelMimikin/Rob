using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CatalogOffer
	{
		public int ServerIndex
		{
			[IsReadOnly]
			get;
			set; }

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

		public Utf8String TechnicalDetailsText_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CurrencyCode
		{
			[IsReadOnly]
			get;
			set; }

		public Result PriceResult
		{
			[IsReadOnly]
			get;
			set; }

		public uint OriginalPrice_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public uint CurrentPrice_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public byte DiscountPercentage
		{
			[IsReadOnly]
			get;
			set; }

		public long ExpirationTimestamp
		{
			[IsReadOnly]
			get;
			set; }

		public uint PurchasedCount_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public int PurchaseLimit
		{
			[IsReadOnly]
			get;
			set; }

		public bool AvailableForPurchase
		{
			[IsReadOnly]
			get;
			set; }

		public ulong OriginalPrice64
		{
			[IsReadOnly]
			get;
			set; }

		public ulong CurrentPrice64
		{
			[IsReadOnly]
			get;
			set; }

		public uint DecimalPoint
		{
			[IsReadOnly]
			get;
			set; }

		public long ReleaseDateTimestamp
		{
			[IsReadOnly]
			get;
			set; }

		public long EffectiveDateTimestamp
		{
			[IsReadOnly]
			get;
			set; }
	}
}
