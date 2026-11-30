using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct UpdateLobbyOptions
	{
		public LobbyModification LobbyModificationHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
