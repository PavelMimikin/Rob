using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct QueryAgeGateCallbackInfo : ICallbackInfo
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

		public Utf8String CountryCode
		{
			[IsReadOnly]
			get;
			set; }

		public uint AgeOfConsent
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
