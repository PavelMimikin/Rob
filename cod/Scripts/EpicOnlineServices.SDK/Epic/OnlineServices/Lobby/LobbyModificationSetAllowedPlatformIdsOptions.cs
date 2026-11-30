using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationSetAllowedPlatformIdsOptions
	{
		public uint[] AllowedPlatformIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
