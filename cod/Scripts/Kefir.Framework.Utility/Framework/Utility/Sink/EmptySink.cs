using System;
using System.Threading.Tasks;

namespace Framework.Utility.Sink
{
	public class EmptySink : ISink, IDisposable
	{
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
