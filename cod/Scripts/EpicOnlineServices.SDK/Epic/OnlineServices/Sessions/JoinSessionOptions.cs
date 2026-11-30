using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct JoinSessionOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }

		public SessionDetails SessionHandle
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public bool PresenceEnabled
		{
			[IsReadOnly]
			get;
			set; }
	}
}
