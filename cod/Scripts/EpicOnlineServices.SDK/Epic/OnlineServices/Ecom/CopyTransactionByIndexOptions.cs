using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyTransactionByIndexOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint TransactionIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
