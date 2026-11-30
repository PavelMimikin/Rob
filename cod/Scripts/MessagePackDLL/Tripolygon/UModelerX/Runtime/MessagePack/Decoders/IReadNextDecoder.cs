namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders
{
	internal interface IReadNextDecoder
	{
		int Read(byte[] bytes, int offset);
	}
}
