using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends
{
	public struct QueryFriendsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
