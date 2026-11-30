using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionInviteAcceptedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SessionId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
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
