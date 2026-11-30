using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends
{
	public struct GetFriendAtIndexOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public int Index
		{
			[IsReadOnly]
			get;
			set; }
	}
}
