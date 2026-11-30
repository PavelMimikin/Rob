using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CheckoutCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TransactionId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CTCToken
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CTCTokenType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CatalogRegion
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
