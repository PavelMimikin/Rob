using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(2)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct StreamConstraints
	{
		public readonly object GuardOpt;

		public readonly long ImageStart;

		public readonly int ImageSize;

		public StreamConstraints(object guardOpt, long startPosition, int imageSize)
		{
			GuardOpt = null;
			ImageStart = 0L;
			ImageSize = 0;
		}
	}
}
