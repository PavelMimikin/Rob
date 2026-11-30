using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyMemberAttributeByIndexOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint AttrIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
