using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct LoginStatusChangedCallbackInfo : ICallbackInfo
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

		public LoginStatus PrevStatus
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
