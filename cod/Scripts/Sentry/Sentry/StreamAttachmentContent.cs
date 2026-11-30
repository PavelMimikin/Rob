using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class StreamAttachmentContent : IAttachmentContent
	{
		private readonly Stream _stream;

		public StreamAttachmentContent(Stream stream)
		{
		}

		public Stream GetStream()
		{
			return null;
		}
	}
}
