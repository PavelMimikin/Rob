using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ModuleReferenceHandle : IEquatable<ModuleReferenceHandle>
	{
		private const uint tokenType = 436207616u;

		private const byte tokenTypeSmall = 26;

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

		private ModuleReferenceHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ModuleReferenceHandle FromRowId(int rowId)
		{
			return default(ModuleReferenceHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ModuleReferenceHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ModuleReferenceHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ModuleReferenceHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ModuleReferenceHandle);
		}

		public static explicit operator ModuleReferenceHandle(EntityHandle handle)
		{
			return default(ModuleReferenceHandle);
		}

		public static bool operator ==(ModuleReferenceHandle left, ModuleReferenceHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ModuleReferenceHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ModuleReferenceHandle left, ModuleReferenceHandle right)
		{
			return false;
		}
	}
}
