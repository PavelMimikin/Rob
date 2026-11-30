using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct GetFriendsExclusiveInputOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
