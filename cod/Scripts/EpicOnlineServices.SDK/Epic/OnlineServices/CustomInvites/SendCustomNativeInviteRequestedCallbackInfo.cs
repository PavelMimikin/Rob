using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SendCustomNativeInviteRequestedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ulong UiEventId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TargetNativeAccountType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TargetUserNativeAccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String InviteId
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
