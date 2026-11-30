using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PooledBlobBuilder : BlobBuilder
	{
		private const int PoolSize = 128;

		private const int ChunkSize = 1024;

		private static readonly System.Reflection.Internal.ObjectPool<PooledBlobBuilder> s_chunkPool;

		private PooledBlobBuilder(int size)
			: base(0)
		{
		}

		public static PooledBlobBuilder GetInstance()
		{
			return null;
		}

		protected override BlobBuilder AllocateChunk(int minimalSize)
		{
			return null;
		}

		protected override void FreeChunk()
		{
		}

		public new void Free()
		{
		}
	}
}
