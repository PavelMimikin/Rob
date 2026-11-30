using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct QueryProductUserIdMappingsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType AccountIdType_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId[] ProductUserIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
