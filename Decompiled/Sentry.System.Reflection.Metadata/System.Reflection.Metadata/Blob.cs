namespace System.Reflection.Metadata;

internal readonly struct Blob
{
	internal readonly byte[] Buffer = null;

	internal readonly int Start = 0;

	public int Length { get; } = 0;

	public bool IsDefault => false;

	internal Blob(byte[] buffer, int start, int length)
	{
	}

	public ArraySegment<byte> GetBytes()
	{
		return default;
	}
}
