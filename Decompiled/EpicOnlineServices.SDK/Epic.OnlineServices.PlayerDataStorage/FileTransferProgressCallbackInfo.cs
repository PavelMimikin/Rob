namespace Epic.OnlineServices.PlayerDataStorage;

public struct FileTransferProgressCallbackInfo : ICallbackInfo
{
	public object ClientData { get; set; }

	public ProductUserId LocalUserId { get; set; }

	public Utf8String Filename { get; set; }

	public uint BytesTransferred { get; set; }

	public uint TotalFileSizeBytes { get; set; }

	public object GetClientData()
	{
		return null;
	}

	public Result? GetResultCode()
	{
		return null;
	}
}
