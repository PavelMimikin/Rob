using Framework.Async.Awaiter;
using Framework.Core.File;

namespace Models.Models.Content
{
	public class ContentDirectory
	{
		private readonly IFile _file;

		private readonly string _path;

		public ContentDirectory(IFile file, string path)
		{
		}

		public byte[] Read(string fileName)
		{
			return null;
		}

		public IAwaiter<byte[]> ReadAsync(string fileName)
		{
			return null;
		}

		public void Write(string fileName, byte[] data)
		{
		}
	}
}
