using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class FileAttachmentContent : IAttachmentContent
	{
		private readonly bool _readFileAsynchronously;

		[CompilerGenerated]
		private readonly string _003CFilePath_003Ek__BackingField;

		internal string FilePath
		{
			[CompilerGenerated]
			get
			{
				return _003CFilePath_003Ek__BackingField;
			}
		}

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
}
