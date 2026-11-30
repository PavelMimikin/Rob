using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ConstantHandle : IEquatable<ConstantHandle>
	{
		private const uint tokenType = 184549376u;

		private const byte tokenTypeSmall = 11;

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

		private ConstantHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ConstantHandle FromRowId(int rowId)
		{
			return default(ConstantHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ConstantHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ConstantHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ConstantHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ConstantHandle);
		}

		public static explicit operator ConstantHandle(EntityHandle handle)
		{
			return default(ConstantHandle);
		}

		public static bool operator ==(ConstantHandle left, ConstantHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ConstantHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ConstantHandle left, ConstantHandle right)
		{
			return false;
		}
	}
}
