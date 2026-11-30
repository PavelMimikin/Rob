using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct OnCustomInviteReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CustomInviteId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Payload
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
