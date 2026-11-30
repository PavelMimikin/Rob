using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Framework.Utility.Sink
{
	public class FileSink : ISink, IDisposable
	{
		[Nullable(1)]
		private readonly FileStream _stream;

		[NullableContext(1)]
		public FileSink(string path)
		{
		}

		public ValueTask Write(ReadOnlyMemory<byte> message)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		public void Dispose()
		{
		}
	}
}
