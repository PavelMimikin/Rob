using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct StandaloneSignatureHandle : IEquatable<StandaloneSignatureHandle>
	{
		private const uint tokenType = 285212672u;

		private const byte tokenTypeSmall = 17;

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

		private StandaloneSignatureHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static StandaloneSignatureHandle FromRowId(int rowId)
		{
			return default(StandaloneSignatureHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(StandaloneSignatureHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(StandaloneSignatureHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator StandaloneSignatureHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(StandaloneSignatureHandle);
		}

		public static explicit operator StandaloneSignatureHandle(EntityHandle handle)
		{
			return default(StandaloneSignatureHandle);
		}

		public static bool operator ==(StandaloneSignatureHandle left, StandaloneSignatureHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(StandaloneSignatureHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(StandaloneSignatureHandle left, StandaloneSignatureHandle right)
		{
			return false;
		}
	}
}
