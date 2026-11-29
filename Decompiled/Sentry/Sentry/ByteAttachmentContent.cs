using System.IO;

namespace Sentry;

public class ByteAttachmentContent : IAttachmentContent
{
	internal byte[] Bytes { get; }

	public ByteAttachmentContent(byte[] bytes)
	{
	}

	public Stream GetStream()
	{
		return null;
	}
}
