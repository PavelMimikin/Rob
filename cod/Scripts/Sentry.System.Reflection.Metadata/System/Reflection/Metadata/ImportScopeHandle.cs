using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ImportScopeHandle : IEquatable<ImportScopeHandle>
	{
		private const uint tokenType = 889192448u;

		private const byte tokenTypeSmall = 53;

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

		private ImportScopeHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ImportScopeHandle FromRowId(int rowId)
		{
			return default(ImportScopeHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ImportScopeHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ImportScopeHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ImportScopeHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ImportScopeHandle);
		}

		public static explicit operator ImportScopeHandle(EntityHandle handle)
		{
			return default(ImportScopeHandle);
		}

		public static bool operator ==(ImportScopeHandle left, ImportScopeHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ImportScopeHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ImportScopeHandle left, ImportScopeHandle right)
		{
			return false;
		}
	}
}
