using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct RedeemEntitlementsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] EntitlementIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
