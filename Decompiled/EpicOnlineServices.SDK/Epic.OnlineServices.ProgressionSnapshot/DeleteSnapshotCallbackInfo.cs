namespace Epic.OnlineServices.ProgressionSnapshot;

public struct DeleteSnapshotCallbackInfo : ICallbackInfo
{
	public Result ResultCode { get; set; }

	public ProductUserId LocalUserId { get; set; }

	public object ClientData { get; set; }

	public object GetClientData()
	{
		return null;
	}

	public Result? GetResultCode()
	{
		return null;
	}
}
