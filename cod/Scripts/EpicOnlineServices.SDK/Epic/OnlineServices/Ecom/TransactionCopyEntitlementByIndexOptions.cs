using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct TransactionCopyEntitlementByIndexOptions
	{
		public uint EntitlementIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
