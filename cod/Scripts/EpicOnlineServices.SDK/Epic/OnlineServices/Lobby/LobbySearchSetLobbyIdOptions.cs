using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchSetLobbyIdOptions
	{
		public Utf8String LobbyId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
