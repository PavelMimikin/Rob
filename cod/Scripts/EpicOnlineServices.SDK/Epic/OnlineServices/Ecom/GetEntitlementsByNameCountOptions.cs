using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetEntitlementsByNameCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String EntitlementName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
