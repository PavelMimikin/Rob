using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyEntitlementByNameAndIndexOptions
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

		public uint Index
		{
			[IsReadOnly]
			get;
			set; }
	}
}
