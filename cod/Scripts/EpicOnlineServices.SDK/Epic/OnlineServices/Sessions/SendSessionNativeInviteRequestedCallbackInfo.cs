using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SendSessionNativeInviteRequestedCallbackInfo : ICallbackInfo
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

		public Utf8String SessionId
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
