using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserExternalAccountByAccountIdOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccountId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
