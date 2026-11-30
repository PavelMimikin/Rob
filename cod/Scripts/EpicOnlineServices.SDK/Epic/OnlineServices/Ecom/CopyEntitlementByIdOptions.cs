using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyEntitlementByIdOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String EntitlementId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
