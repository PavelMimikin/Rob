using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct RejectInviteOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String InviteId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
