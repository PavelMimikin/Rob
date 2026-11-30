using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct HideFriendsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
