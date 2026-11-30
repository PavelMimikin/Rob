using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct OnClientIntegrityViolatedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatClientViolationType ViolationType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ViolationMessage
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
