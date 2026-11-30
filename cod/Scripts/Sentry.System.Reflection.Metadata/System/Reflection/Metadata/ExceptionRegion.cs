using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ExceptionRegion
	{
		private readonly ExceptionRegionKind _kind;

		private readonly int _tryOffset;

		private readonly int _tryLength;

		private readonly int _handlerOffset;

		private readonly int _handlerLength;

		private readonly int _classTokenOrFilterOffset;

		public ExceptionRegionKind Kind
		{
			get
			{
				return ExceptionRegionKind.Catch;
			}
		}

		public int TryOffset
		{
			get
			{
				return 0;
			}
		}

		public int TryLength
		{
			get
			{
				return 0;
			}
		}

		public int HandlerOffset
		{
			get
			{
				return 0;
			}
		}

		public int HandlerLength
		{
			get
			{
				return 0;
			}
		}

		public int FilterOffset
		{
			get
			{
				return 0;
			}
		}

		public EntityHandle CatchType
		{
			get
			{
				return default(EntityHandle);
			}
		}

		internal ExceptionRegion(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, int classTokenOrFilterOffset)
		{
			_kind = ExceptionRegionKind.Catch;
			_tryOffset = 0;
			_tryLength = 0;
			_handlerOffset = 0;
			_handlerLength = 0;
			_classTokenOrFilterOffset = 0;
		}
	}
}
