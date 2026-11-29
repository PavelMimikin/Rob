namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixFloat : ISingleDecoder
{
	internal static readonly ISingleDecoder Instance;

	private FixFloat()
	{
	}

	public float Read(byte[] bytes, int offset, out int readSize)
	{
		readSize = default;
		return 0f;
	}
}
