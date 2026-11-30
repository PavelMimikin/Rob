using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct ActiveSessionInfo
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public OnlineSessionState State
		{
			[IsReadOnly]
			get;
			set; }

		public SessionDetailsInfo? SessionDetails
		{
			[IsReadOnly]
			get;
			set; }
	}
}
