using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchSetTargetUserIdOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
