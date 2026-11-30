using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodDefinitionHandle : IEquatable<System.Reflection.Metadata.MethodDefinitionHandle>
	{
		private const uint tokenType = 100663296u;

		private const byte tokenTypeSmall = 6;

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

		private MethodDefinitionHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static System.Reflection.Metadata.MethodDefinitionHandle FromRowId(int rowId)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator System.Reflection.Metadata.MethodDefinitionHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		public static explicit operator System.Reflection.Metadata.MethodDefinitionHandle(EntityHandle handle)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		public static bool operator ==(System.Reflection.Metadata.MethodDefinitionHandle left, System.Reflection.Metadata.MethodDefinitionHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.MethodDefinitionHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(System.Reflection.Metadata.MethodDefinitionHandle left, System.Reflection.Metadata.MethodDefinitionHandle right)
		{
			return false;
		}

		public System.Reflection.Metadata.MethodDebugInformationHandle ToDebugInformationHandle()
		{
			return default(System.Reflection.Metadata.MethodDebugInformationHandle);
		}
	}
}
