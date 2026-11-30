using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ModuleDefinitionHandle : IEquatable<ModuleDefinitionHandle>
	{
		private const uint tokenType = 0u;

		private const byte tokenTypeSmall = 0;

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

		internal ModuleDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ModuleDefinitionHandle FromRowId(int rowId)
		{
			return default(ModuleDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ModuleDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ModuleDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ModuleDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ModuleDefinitionHandle);
		}

		public static explicit operator ModuleDefinitionHandle(EntityHandle handle)
		{
			return default(ModuleDefinitionHandle);
		}

		public static bool operator ==(ModuleDefinitionHandle left, ModuleDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ModuleDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ModuleDefinitionHandle left, ModuleDefinitionHandle right)
		{
			return false;
		}
	}
}
