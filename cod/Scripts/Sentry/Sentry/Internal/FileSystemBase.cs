using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class FileSystemBase : IFileSystem
	{
		public IEnumerable<string> EnumerateFiles(string path)
		{
			return null;
		}

		public IEnumerable<string> EnumerateFiles(string path, string searchPattern)
		{
			return null;
		}

		public IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption searchOption)
		{
			return null;
		}

		public bool DirectoryExists(string path)
		{
			return false;
		}

		public bool FileExists(string path)
		{
			return false;
		}

		public DateTimeOffset GetFileCreationTime(string path)
		{
			return default(DateTimeOffset);
		}

		public string ReadAllTextFromFile(string path)
		{
			return null;
		}

		public Stream OpenFileForReading(string path)
		{
			return null;
		}

		public abstract bool CreateDirectory(string path);

		public abstract bool DeleteDirectory(string path, bool recursive = false);

		public abstract bool CreateFileForWriting(string path, out Stream fileStream);

		public abstract bool WriteAllTextToFile(string path, string contents);

		public abstract bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false);

		public abstract bool DeleteFile(string path);
	}
}
