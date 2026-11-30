using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct SandboxIdItemOwnership
	{
		public Utf8String SandboxId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] OwnedCatalogItemIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
