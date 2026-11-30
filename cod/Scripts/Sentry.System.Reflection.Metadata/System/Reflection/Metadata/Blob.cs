using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct Blob
	{
		[Nullable(1)]
		internal readonly byte[] Buffer;

		internal readonly int Start;

		[CompilerGenerated]
		private readonly int _003CLength_003Ek__BackingField;

		public int Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

		public bool IsDefault
		{
			get
			{
				return false;
			}
		}

		[NullableContext(1)]
		internal Blob(byte[] buffer, int start, int length)
		{
			Buffer = null;
			Start = 0;
			_003CLength_003Ek__BackingField = 0;
		}

		public ArraySegment<byte> GetBytes()
		{
			return default(ArraySegment<byte>);
		}
	}
}
