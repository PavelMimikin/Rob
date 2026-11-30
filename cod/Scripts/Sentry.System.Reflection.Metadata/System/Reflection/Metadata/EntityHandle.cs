using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct EntityHandle : IEquatable<EntityHandle>
	{
		private readonly uint _vToken;

		public static readonly ModuleDefinitionHandle ModuleDefinition;

		public static readonly AssemblyDefinitionHandle AssemblyDefinition;

		internal uint Type
		{
			get
			{
				return 0u;
			}
		}

		internal uint VType
		{
			get
			{
				return 0u;
			}
		}

		internal bool IsVirtual
		{
			get
			{
				return false;
			}
		}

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

		internal uint SpecificHandleValue
		{
			get
			{
				return 0u;
			}
		}

		public System.Reflection.Metadata.HandleKind Kind
		{
			get
			{
				return System.Reflection.Metadata.HandleKind.ModuleDefinition;
			}
		}

		internal int Token
		{
			get
			{
				return 0;
			}
		}

		internal EntityHandle(uint vToken)
		{
			_vToken = 0u;
		}

		public static implicit operator System.Reflection.Metadata.Handle(EntityHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static explicit operator EntityHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(EntityHandle);
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(EntityHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(EntityHandle left, EntityHandle right)
		{
			return false;
		}

		public static bool operator !=(EntityHandle left, EntityHandle right)
		{
			return false;
		}

		internal static int Compare(EntityHandle left, EntityHandle right)
		{
			return 0;
		}
	}
}
