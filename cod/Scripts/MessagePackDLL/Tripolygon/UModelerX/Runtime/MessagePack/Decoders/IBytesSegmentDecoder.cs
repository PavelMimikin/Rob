using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders
{
	internal interface IBytesSegmentDecoder
	{
		ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize);
	}
}
