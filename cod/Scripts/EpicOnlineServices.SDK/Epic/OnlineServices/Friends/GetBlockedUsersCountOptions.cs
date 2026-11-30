using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends
{
	public struct GetBlockedUsersCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
