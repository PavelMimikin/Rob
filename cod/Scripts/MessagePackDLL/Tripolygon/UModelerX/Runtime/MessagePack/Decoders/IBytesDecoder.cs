namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders
{
	internal interface IBytesDecoder
	{
		byte[] Read(byte[] bytes, int offset, out int readSize);
	}
}
