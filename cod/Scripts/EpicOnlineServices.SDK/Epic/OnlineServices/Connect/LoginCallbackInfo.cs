using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct LoginCallbackInfo : ICallbackInfo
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

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ContinuanceToken ContinuanceToken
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
