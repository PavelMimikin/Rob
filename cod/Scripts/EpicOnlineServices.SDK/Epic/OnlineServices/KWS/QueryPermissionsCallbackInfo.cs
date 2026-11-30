using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct QueryPermissionsCallbackInfo : ICallbackInfo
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

		public Utf8String KWSUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DateOfBirth
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsMinor
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ParentEmail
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
