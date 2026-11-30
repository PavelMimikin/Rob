using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct ItemOwnership
	{
		public Utf8String Id
		{
			[IsReadOnly]
			get;
			set; }

		public OwnershipStatus OwnershipStatus
		{
			[IsReadOnly]
			get;
			set; }
	}
}
