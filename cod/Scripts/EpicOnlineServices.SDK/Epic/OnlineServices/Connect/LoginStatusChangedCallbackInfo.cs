using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct LoginStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public LoginStatus PreviousStatus
		{
			[IsReadOnly]
			get;
			set; }

		public LoginStatus CurrentStatus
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
