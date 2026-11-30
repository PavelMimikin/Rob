using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserExternalAccountByAccountTypeOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType AccountIdType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
