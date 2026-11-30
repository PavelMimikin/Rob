using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyEntitlementByIndexOptions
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
	}
}
