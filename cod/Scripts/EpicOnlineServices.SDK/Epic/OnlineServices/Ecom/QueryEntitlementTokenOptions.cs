using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryEntitlementTokenOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] EntitlementNames
		{
			[IsReadOnly]
			get;
			set; }
	}
}
