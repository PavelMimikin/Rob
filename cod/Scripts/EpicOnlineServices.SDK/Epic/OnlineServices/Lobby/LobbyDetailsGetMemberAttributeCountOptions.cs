using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsGetMemberAttributeCountOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
