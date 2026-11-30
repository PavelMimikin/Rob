using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct RejectInviteOptions
	{
		public Utf8String InviteId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
