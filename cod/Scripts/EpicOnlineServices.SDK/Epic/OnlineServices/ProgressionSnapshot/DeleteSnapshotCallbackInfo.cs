using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct DeleteSnapshotCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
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
