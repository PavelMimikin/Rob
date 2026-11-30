using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationSetBucketIdOptions
	{
		public Utf8String BucketId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
