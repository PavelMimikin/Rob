using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct UpdateSessionCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SessionName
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
