using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyLastRedeemedEntitlementByIndexOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint RedeemedEntitlementIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
