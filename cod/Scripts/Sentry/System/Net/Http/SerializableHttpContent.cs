using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Net.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class SerializableHttpContent : HttpContent
	{
		protected virtual void SerializeToStream(Stream stream, [Nullable(2)] TransportContext context, CancellationToken cancellationToken)
		{
		}

		internal Stream ReadAsStream(CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
