using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalVariableHandle : IEquatable<LocalVariableHandle>
	{
		private const uint tokenType = 855638016u;

		private const byte tokenTypeSmall = 51;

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

		private LocalVariableHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static LocalVariableHandle FromRowId(int rowId)
		{
			return default(LocalVariableHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(LocalVariableHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(LocalVariableHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator LocalVariableHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(LocalVariableHandle);
		}

		public static explicit operator LocalVariableHandle(EntityHandle handle)
		{
			return default(LocalVariableHandle);
		}

		public static bool operator ==(LocalVariableHandle left, LocalVariableHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(LocalVariableHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(LocalVariableHandle left, LocalVariableHandle right)
		{
			return false;
		}
	}
}
