using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ManifestResourceHandle : IEquatable<ManifestResourceHandle>
	{
		private const uint tokenType = 671088640u;

		private const byte tokenTypeSmall = 40;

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

		private ManifestResourceHandle(int rowId)
		{
			_rowId = 0;
		}

		internal static ManifestResourceHandle FromRowId(int rowId)
		{
			return default(ManifestResourceHandle);
		}

		public static implicit operator System.Reflection.Metadata.Handle(ManifestResourceHandle handle)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static implicit operator EntityHandle(ManifestResourceHandle handle)
		{
			return default(EntityHandle);
		}

		public static explicit operator ManifestResourceHandle(System.Reflection.Metadata.Handle handle)
		{
			return default(ManifestResourceHandle);
		}

		public static explicit operator ManifestResourceHandle(EntityHandle handle)
		{
			return default(ManifestResourceHandle);
		}

		public static bool operator ==(ManifestResourceHandle left, ManifestResourceHandle right)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ManifestResourceHandle other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator !=(ManifestResourceHandle left, ManifestResourceHandle right)
		{
			return false;
		}
	}
}
