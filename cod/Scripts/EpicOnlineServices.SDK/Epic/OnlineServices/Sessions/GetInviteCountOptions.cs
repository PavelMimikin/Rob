using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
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
