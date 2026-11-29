namespace Epic.OnlineServices.AntiCheatClient;

public struct OnClientIntegrityViolatedCallbackInfo : ICallbackInfo
{
	public object ClientData { get; set; }

	public AntiCheatClientViolationType ViolationType { get; set; }

	public Utf8String ViolationMessage { get; set; }

	public object GetClientData()
	{
		return null;
	}

	public Result? GetResultCode()
	{
		return null;
	}
}
