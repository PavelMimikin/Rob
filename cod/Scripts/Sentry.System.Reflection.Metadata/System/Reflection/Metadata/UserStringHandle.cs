using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct UserStringHandle : IEquatable<UserStringHandle>
	{
		private readonly int _offset;

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		private UserStringHandle(int offset)
		{
			_offset = 0;
		}

		internal static UserStringHandle FromOffset(int heapOffset)
		{
			return default(UserStringHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(UserStringHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static explicit operator UserStringHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(UserStringHandle);
		}

		internal int GetHeapOffset()
		{
			return 0;
		}

		public static bool operator ==(UserStringHandle left, UserStringHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(UserStringHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(UserStringHandle left, UserStringHandle right)
		{
			return false;
		}
	}
}
