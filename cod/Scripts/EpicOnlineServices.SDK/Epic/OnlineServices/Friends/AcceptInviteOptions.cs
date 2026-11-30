using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends
{
	public struct AcceptInviteOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
