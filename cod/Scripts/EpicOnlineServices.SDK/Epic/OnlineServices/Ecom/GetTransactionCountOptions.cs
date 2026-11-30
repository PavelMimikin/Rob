using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetTransactionCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
