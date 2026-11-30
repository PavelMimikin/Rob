using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct GetInviteIdByIndexOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint Index
		{
			[IsReadOnly]
			get;
			set; }
	}
}
