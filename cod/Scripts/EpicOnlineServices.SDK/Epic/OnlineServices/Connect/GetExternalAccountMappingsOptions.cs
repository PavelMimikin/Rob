using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct GetExternalAccountMappingsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType AccountIdType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TargetExternalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
