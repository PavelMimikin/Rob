using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct WriteFileDataCallbackInfo : ICallbackInfo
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

		public Utf8String Filename
		{
			[IsReadOnly]
			get;
			set; }

		public uint DataBufferLengthBytes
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
