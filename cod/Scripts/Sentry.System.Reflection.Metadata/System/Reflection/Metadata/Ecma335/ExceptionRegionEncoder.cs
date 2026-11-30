using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct ExceptionRegionEncoder
	{
		private const int TableHeaderSize = 4;

		private const int SmallRegionSize = 12;

		private const int FatRegionSize = 24;

		private const int ThreeBytesMaxValue = 16777215;

		internal const int MaxSmallExceptionRegions = 20;

		internal const int MaxExceptionRegions = 699050;

		[CompilerGenerated]
		private readonly BlobBuilder _003CBuilder_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasSmallFormat_003Ek__BackingField;

		public BlobBuilder Builder
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilder_003Ek__BackingField;
			}
		}

		public bool HasSmallFormat
		{
			[CompilerGenerated]
			get
			{
				return _003CHasSmallFormat_003Ek__BackingField;
			}
		}

		internal ExceptionRegionEncoder(BlobBuilder builder, bool hasSmallFormat)
		{
			_003CBuilder_003Ek__BackingField = null;
			_003CHasSmallFormat_003Ek__BackingField = false;
		}

		public static bool IsSmallRegionCount(int exceptionRegionCount)
		{
			return false;
		}

		public static bool IsSmallExceptionRegion(int startOffset, int length)
		{
			return false;
		}

		internal static bool IsSmallExceptionRegionFromBounds(int startOffset, int endOffset)
		{
			return false;
		}

		internal static int GetExceptionTableSize(int exceptionRegionCount, bool isSmallFormat)
		{
			return 0;
		}

		internal static bool IsExceptionRegionCountInBounds(int exceptionRegionCount)
		{
			return false;
		}

		internal static bool IsValidCatchTypeHandle(EntityHandle catchType)
		{
			return false;
		}

		internal static ExceptionRegionEncoder SerializeTableHeader(BlobBuilder builder, int exceptionRegionCount, bool hasSmallRegions)
		{
			return default(ExceptionRegionEncoder);
		}

		public ExceptionRegionEncoder AddFinally(int tryOffset, int tryLength, int handlerOffset, int handlerLength)
		{
			return default(ExceptionRegionEncoder);
		}

		public ExceptionRegionEncoder AddFault(int tryOffset, int tryLength, int handlerOffset, int handlerLength)
		{
			return default(ExceptionRegionEncoder);
		}

		public ExceptionRegionEncoder AddCatch(int tryOffset, int tryLength, int handlerOffset, int handlerLength, EntityHandle catchType)
		{
			return default(ExceptionRegionEncoder);
		}

		public ExceptionRegionEncoder AddFilter(int tryOffset, int tryLength, int handlerOffset, int handlerLength, int filterOffset)
		{
			return default(ExceptionRegionEncoder);
		}

		public ExceptionRegionEncoder Add(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, EntityHandle catchType = default(EntityHandle), int filterOffset = 0)
		{
			return default(ExceptionRegionEncoder);
		}

		internal void AddUnchecked(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, int catchTokenOrOffset)
		{
		}
	}
}
