using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct CopyLobbyDetailsHandleByUiEventIdOptions
	{
		public ulong UiEventId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
