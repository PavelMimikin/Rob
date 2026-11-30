using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends
{
	public struct GetFriendsCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
