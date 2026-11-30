using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ExportedTypeHandle : IEquatable<ExportedTypeHandle>
	{
		private const uint tokenType = 654311424u;

		private const byte tokenTypeSmall = 39;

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

		private ExportedTypeHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ExportedTypeHandle FromRowId(int rowId)
		{
			return default(ExportedTypeHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ExportedTypeHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ExportedTypeHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ExportedTypeHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ExportedTypeHandle);
		}

		public static explicit operator ExportedTypeHandle(EntityHandle handle)
		{
			return default(ExportedTypeHandle);
		}

		public static bool operator ==(ExportedTypeHandle left, ExportedTypeHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ExportedTypeHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ExportedTypeHandle left, ExportedTypeHandle right)
		{
			return false;
		}
	}
}
