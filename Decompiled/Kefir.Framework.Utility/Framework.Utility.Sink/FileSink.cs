using System;
using System.IO;
using System.Threading.Tasks;

namespace Framework.Utility.Sink;

public class FileSink : ISink, IDisposable
{
	private readonly FileStream _stream;

	public FileSink(string path)
	{
	}

	public ValueTask Write(ReadOnlyMemory<byte> message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void Dispose()
	{
	}
}
