using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct CustomDebugInformationHandle : IEquatable<CustomDebugInformationHandle>
	{
		private const uint tokenType = 922746880u;

		private const byte tokenTypeSmall = 55;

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

		private CustomDebugInformationHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static CustomDebugInformationHandle FromRowId(int rowId)
		{
			return default(CustomDebugInformationHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(CustomDebugInformationHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(CustomDebugInformationHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator CustomDebugInformationHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(CustomDebugInformationHandle);
		}

		public static explicit operator CustomDebugInformationHandle(EntityHandle handle)
		{
			return default(CustomDebugInformationHandle);
		}

		public static bool operator ==(CustomDebugInformationHandle left, CustomDebugInformationHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(CustomDebugInformationHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(CustomDebugInformationHandle left, CustomDebugInformationHandle right)
		{
			return false;
		}
	}
}
