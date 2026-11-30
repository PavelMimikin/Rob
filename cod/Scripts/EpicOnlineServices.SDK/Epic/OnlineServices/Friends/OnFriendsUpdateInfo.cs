using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends
{
	public struct OnFriendsUpdateInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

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

		public FriendsStatus PreviousStatus
		{
			[IsReadOnly]
			get;
			set; }

		public FriendsStatus CurrentStatus
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
