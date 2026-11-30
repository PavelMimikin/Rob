using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct GetProductUserIdMappingOptions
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

		public ProductUserId TargetProductUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
