using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOwnershipBySandboxIdsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] SandboxIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
