using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyLastRedeemEntitlementsResultByIndexOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint EntitlementIndex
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
