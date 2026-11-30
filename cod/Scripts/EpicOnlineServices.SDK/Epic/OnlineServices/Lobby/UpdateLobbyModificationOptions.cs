using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct UpdateLobbyModificationOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LobbyId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
