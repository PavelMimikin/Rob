namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class Int32Single : ISingleDecoder
{
	internal static readonly ISingleDecoder Instance;

	private Int32Single()
	{
	}

	public float Read(byte[] bytes, int offset, out int readSize)
	{
		readSize = default;
		return 0f;
	}
}
