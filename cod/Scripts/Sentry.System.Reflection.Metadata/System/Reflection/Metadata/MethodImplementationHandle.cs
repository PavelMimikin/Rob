using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodImplementationHandle : IEquatable<MethodImplementationHandle>
	{
		private const uint tokenType = 419430400u;

		private const byte tokenTypeSmall = 25;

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

		private MethodImplementationHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static MethodImplementationHandle FromRowId(int rowId)
		{
			return default(MethodImplementationHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(MethodImplementationHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(MethodImplementationHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator MethodImplementationHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(MethodImplementationHandle);
		}

		public static explicit operator MethodImplementationHandle(EntityHandle handle)
		{
			return default(MethodImplementationHandle);
		}

		public static bool operator ==(MethodImplementationHandle left, MethodImplementationHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(MethodImplementationHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(MethodImplementationHandle left, MethodImplementationHandle right)
		{
			return false;
		}
	}
}
