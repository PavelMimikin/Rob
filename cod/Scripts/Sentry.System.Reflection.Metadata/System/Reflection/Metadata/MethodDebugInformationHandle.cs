using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodDebugInformationHandle : IEquatable<System.Reflection.Metadata.MethodDebugInformationHandle>
	{
		private const uint tokenType = 822083584u;

		private const byte tokenTypeSmall = 49;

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

		private MethodDebugInformationHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static System.Reflection.Metadata.MethodDebugInformationHandle FromRowId(int rowId)
		{
			return default(System.Reflection.Metadata.MethodDebugInformationHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator System.Reflection.Metadata.MethodDebugInformationHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(System.Reflection.Metadata.MethodDebugInformationHandle);
		}

		public static explicit operator System.Reflection.Metadata.MethodDebugInformationHandle(EntityHandle handle)
		{
			return default(System.Reflection.Metadata.MethodDebugInformationHandle);
		}

		public static bool operator ==(System.Reflection.Metadata.MethodDebugInformationHandle left, System.Reflection.Metadata.MethodDebugInformationHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.MethodDebugInformationHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(System.Reflection.Metadata.MethodDebugInformationHandle left, System.Reflection.Metadata.MethodDebugInformationHandle right)
		{
			return false;
		}

		public System.Reflection.Metadata.MethodDefinitionHandle ToDefinitionHandle()
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}
	}
}
