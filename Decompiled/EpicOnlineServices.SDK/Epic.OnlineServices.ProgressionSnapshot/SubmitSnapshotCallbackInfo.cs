namespace Epic.OnlineServices.ProgressionSnapshot;

public struct SubmitSnapshotCallbackInfo : ICallbackInfo
{
	public Result ResultCode { get; set; }

	public uint SnapshotId { get; set; }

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
