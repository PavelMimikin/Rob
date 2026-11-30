using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct GetInviteCountOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
