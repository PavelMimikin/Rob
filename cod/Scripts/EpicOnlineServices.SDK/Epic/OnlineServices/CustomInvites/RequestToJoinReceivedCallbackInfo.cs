using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct RequestToJoinReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId FromUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId ToUserId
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
