using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsInfo
	{
		public Utf8String SessionId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String HostAddress
		{
			[IsReadOnly]
			get;
			set; }

		public uint NumOpenPublicConnections
		{
			[IsReadOnly]
			get;
			set; }

		public SessionDetailsSettings? Settings
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId OwnerUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String OwnerServerClientId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
