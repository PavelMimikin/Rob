namespace Game.Global.StreamerMode;

public readonly struct StreamerSoftwareError(StreamerSoftwareError.ErrorType type, string message)
{
	public enum ErrorType
	{
		Fatal,
		Rejected
	}

	public ErrorType Type { get; } = ErrorType.Fatal;

	public string Message { get; } = null;
}
