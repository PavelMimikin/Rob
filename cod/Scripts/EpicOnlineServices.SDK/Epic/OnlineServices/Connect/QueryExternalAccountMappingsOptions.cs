using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct QueryExternalAccountMappingsOptions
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

		public Utf8String[] ExternalAccountIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
