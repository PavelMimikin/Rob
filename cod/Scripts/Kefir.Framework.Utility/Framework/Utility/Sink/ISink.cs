using System;
using System.Threading.Tasks;

namespace Framework.Utility.Sink
{
	public interface ISink : IDisposable
	{
		ValueTask Write(ReadOnlyMemory<byte> message);
	}
}
