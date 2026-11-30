using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalConstantHandle : IEquatable<LocalConstantHandle>
	{
		private const uint tokenType = 872415232u;

		private const byte tokenTypeSmall = 52;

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

		private LocalConstantHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static LocalConstantHandle FromRowId(int rowId)
		{
			return default(LocalConstantHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(LocalConstantHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(LocalConstantHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator LocalConstantHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(LocalConstantHandle);
		}

		public static explicit operator LocalConstantHandle(EntityHandle handle)
		{
			return default(LocalConstantHandle);
		}

		public static bool operator ==(LocalConstantHandle left, LocalConstantHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(LocalConstantHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(LocalConstantHandle left, LocalConstantHandle right)
		{
			return false;
		}
	}
}
