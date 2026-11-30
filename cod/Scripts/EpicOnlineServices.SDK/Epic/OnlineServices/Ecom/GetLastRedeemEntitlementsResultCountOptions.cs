using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetLastRedeemEntitlementsResultCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public RedeemEntitlementsResultListType ResultType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
