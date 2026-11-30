using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders
{
	internal interface IDateTimeDecoder
	{
		DateTime Read(byte[] bytes, int offset, out int readSize);
	}
}
