using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct CopySessionHandleForPresenceOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
