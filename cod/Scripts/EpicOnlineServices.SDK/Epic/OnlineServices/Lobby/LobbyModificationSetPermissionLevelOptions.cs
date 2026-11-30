using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationSetPermissionLevelOptions
	{
		public LobbyPermissionLevel PermissionLevel
		{
			[IsReadOnly]
			get;
			set; }
	}
}
