using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetPermissionLevelOptions
	{
		public OnlineSessionPermissionLevel PermissionLevel
		{
			[IsReadOnly]
			get;
			set; }
	}
}
