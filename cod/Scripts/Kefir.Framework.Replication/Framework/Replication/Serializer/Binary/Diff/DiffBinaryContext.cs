using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Replication.Serializer.Binary.Diff
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsReadOnly]
	public struct DiffBinaryContext
	{
		public readonly IBinaryWriteStream Stream;

		public readonly int SinceTick;

		public DiffBinaryContext(IBinaryWriteStream stream, int sinceTick)
		{
			Stream = null;
			SinceTick = 0;
		}
	}
}
