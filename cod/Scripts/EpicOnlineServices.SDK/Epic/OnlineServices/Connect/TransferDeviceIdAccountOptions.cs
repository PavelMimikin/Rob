using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct TransferDeviceIdAccountOptions
	{
		public ProductUserId PrimaryLocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalDeviceUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId ProductUserIdToPreserve
		{
			[IsReadOnly]
			get;
			set; }
	}
}
