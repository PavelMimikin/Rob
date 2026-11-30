using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders
{
	internal interface IStringSegmentDecoder
	{
		ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize);
	}
}
