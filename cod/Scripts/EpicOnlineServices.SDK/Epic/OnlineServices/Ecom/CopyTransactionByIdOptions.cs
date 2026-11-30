using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyTransactionByIdOptions
	{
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
	}
}
