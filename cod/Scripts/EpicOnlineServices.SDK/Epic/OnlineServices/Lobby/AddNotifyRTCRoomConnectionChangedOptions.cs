using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct AddNotifyRTCRoomConnectionChangedOptions
	{
		public Utf8String LobbyId_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }
	}
}
