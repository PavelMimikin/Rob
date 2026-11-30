using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GuidHandle : IEquatable<GuidHandle>
	{
		private readonly int _index;

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		internal int Index
		{
			get
			{
				return 0;
			}
		}

		private GuidHandle(int index)
		{
			_index = 0;
		}

		internal static GuidHandle FromIndex(int heapIndex)
		{
			return default(GuidHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(GuidHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static explicit operator GuidHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(GuidHandle);
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(GuidHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(GuidHandle left, GuidHandle right)
		{
			return false;
		}

		public static bool operator !=(GuidHandle left, GuidHandle right)
		{
			return false;
		}
	}
}
