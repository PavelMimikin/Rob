using System.IO;
using System.Threading;

namespace System.Net.Http;

internal abstract class SerializableHttpContent : HttpContent
{
	protected new virtual void SerializeToStream(Stream stream, TransportContext? context, CancellationToken cancellationToken)
	{
	}

	internal new Stream ReadAsStream(CancellationToken cancellationToken)
	{
		return null;
	}
}
