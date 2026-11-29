namespace Epic.OnlineServices.UI;

public struct OnScreenKeyboardRequestedCallbackInfo : ICallbackInfo
{
	public object ClientData { get; set; }

	public OnScreenKeyboardType Type { get; set; }

	public object GetClientData()
	{
		return null;
	}

	public Result? GetResultCode()
	{
		return null;
	}
}
