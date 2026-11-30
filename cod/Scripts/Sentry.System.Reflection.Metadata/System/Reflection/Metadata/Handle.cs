using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct Handle : IEquatable<System.Reflection.Metadata.Handle>
	{
		private readonly int _value;

		private readonly byte _vType;

		public static readonly ModuleDefinitionHandle ModuleDefinition;

		public static readonly AssemblyDefinitionHandle AssemblyDefinition;

		internal int RowId
		{
			get
			{
				return 0;
			}
		}

		internal int Offset
		{
			get
			{
				return 0;
			}
		}

		internal uint EntityHandleType
		{
			get
			{
				return 0u;
			}
		}

		internal uint Type
		{
			get
			{
				return 0u;
			}
		}

		internal uint EntityHandleValue
		{
			get
			{
				return 0u;
			}
		}

		internal uint SpecificEntityHandleValue
		{
			get
			{
				return 0u;
			}
		}

		internal byte VType
		{
			get
			{
				return 0;
			}
		}

		internal bool IsVirtual
		{
			get
			{
				return false;
			}
		}

		internal bool IsHeapHandle
		{
			get
			{
				return false;
			}
		}

		public System.Reflection.Metadata.HandleKind Kind
		{
			get
			{
				return System.Reflection.Metadata.HandleKind.ModuleDefinition;
			}
		}

		public bool IsNil
		{
			get
			{
				return false;
			}
		}

		internal bool IsEntityOrUserStringHandle
		{
			get
			{
				return false;
			}
		}

		internal int Token
		{
			get
			{
				return 0;
			}
		}

		internal static System.Reflection.Metadata.Handle FromVToken(uint vToken)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		internal Handle(byte vType, int value)
		{
			_value = 0;
			_vType = 0;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.Handle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(System.Reflection.Metadata.Handle left, System.Reflection.Metadata.Handle right)
		{
			return false;
		}

		public static bool operator !=(System.Reflection.Metadata.Handle left, System.Reflection.Metadata.Handle right)
		{
			return false;
		}

		internal static int Compare(System.Reflection.Metadata.Handle left, System.Reflection.Metadata.Handle right)
		{
			return 0;
		}
	}
}
