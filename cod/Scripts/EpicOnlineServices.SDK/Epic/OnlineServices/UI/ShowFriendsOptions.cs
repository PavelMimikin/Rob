using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct ShowFriendsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
