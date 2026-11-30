using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct CustomAttributeHandle : IEquatable<CustomAttributeHandle>
	{
		private const uint tokenType = 201326592u;

		private const byte tokenTypeSmall = 12;

		private readonly int _rowId;

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		internal int RowId
		{
			get
			{
				return 0;
			}
		}

		private CustomAttributeHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static CustomAttributeHandle FromRowId(int rowId)
		{
			return default(CustomAttributeHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(CustomAttributeHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(CustomAttributeHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator CustomAttributeHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(CustomAttributeHandle);
		}

		public static explicit operator CustomAttributeHandle(EntityHandle handle)
		{
			return default(CustomAttributeHandle);
		}

		public static bool operator ==(CustomAttributeHandle left, CustomAttributeHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(CustomAttributeHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(CustomAttributeHandle left, CustomAttributeHandle right)
		{
			return false;
		}
	}
}
