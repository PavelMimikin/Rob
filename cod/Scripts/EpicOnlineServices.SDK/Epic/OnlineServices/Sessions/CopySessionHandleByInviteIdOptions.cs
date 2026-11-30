using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct CopySessionHandleByInviteIdOptions
	{
		public Utf8String InviteId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
