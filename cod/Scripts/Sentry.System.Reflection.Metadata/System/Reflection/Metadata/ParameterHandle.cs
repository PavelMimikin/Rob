using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ParameterHandle : IEquatable<ParameterHandle>
	{
		private const uint tokenType = 134217728u;

		private const byte tokenTypeSmall = 8;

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

		private ParameterHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ParameterHandle FromRowId(int rowId)
		{
			return default(ParameterHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ParameterHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ParameterHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ParameterHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ParameterHandle);
		}

		public static explicit operator ParameterHandle(EntityHandle handle)
		{
			return default(ParameterHandle);
		}

		public static bool operator ==(ParameterHandle left, ParameterHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ParameterHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ParameterHandle left, ParameterHandle right)
		{
			return false;
		}
	}
}
