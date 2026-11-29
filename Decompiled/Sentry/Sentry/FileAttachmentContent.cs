using System.IO;

namespace Sentry;

public class FileAttachmentContent : IAttachmentContent
{
	private readonly bool _readFileAsynchronously;

	internal string FilePath { get; }

	public FileAttachmentContent(string filePath)
	{
	}

	public FileAttachmentContent(string filePath, bool readFileAsynchronously)
	{
	}

	public Stream GetStream()
	{
		return null;
	}
}
