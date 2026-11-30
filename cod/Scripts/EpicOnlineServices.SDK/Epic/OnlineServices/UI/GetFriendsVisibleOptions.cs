using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct GetFriendsVisibleOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
