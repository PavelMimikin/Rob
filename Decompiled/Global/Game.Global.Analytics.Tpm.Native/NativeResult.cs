namespace Game.Global.Analytics.Tpm.Native;

public readonly struct NativeResult<T>
{
	public T Value { get; } = default;

	public NativeError Error { get; } = null;

	public bool IsSuccess => false;

	private NativeResult(T value, NativeError error)
	{
	}

	public static NativeResult<T> Success(T value)
	{
		return default;
	}

	public static NativeResult<T> Fail(NativeError error)
	{
		return default;
	}

	public static NativeResult<T> Fail(string domain, uint code)
	{
		return default;
	}
}
