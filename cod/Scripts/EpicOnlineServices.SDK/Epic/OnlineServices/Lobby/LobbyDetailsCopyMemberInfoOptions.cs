using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyMemberInfoOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
