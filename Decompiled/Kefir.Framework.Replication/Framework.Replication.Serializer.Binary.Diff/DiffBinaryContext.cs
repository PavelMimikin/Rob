using Framework.Core.BinaryStream;

namespace Framework.Replication.Serializer.Binary.Diff;

public readonly struct DiffBinaryContext(IBinaryWriteStream stream, int sinceTick)
{
	public readonly IBinaryWriteStream Stream = null;

	public readonly int SinceTick = 0;
}
