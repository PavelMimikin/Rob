using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ReadWriteFileSystem : FileSystemBase
	{
		public override bool CreateDirectory(string path)
		{
			return false;
		}

		public override bool DeleteDirectory(string path, bool recursive = false)
		{
			return false;
		}

		public override bool CreateFileForWriting(string path, out Stream fileStream)
		{
			fileStream = null;
			return false;
		}

		public override bool WriteAllTextToFile(string path, string contents)
		{
			return false;
		}

		public override bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false)
		{
			return false;
		}

		public override bool DeleteFile(string path)
		{
			return false;
		}
	}
}
