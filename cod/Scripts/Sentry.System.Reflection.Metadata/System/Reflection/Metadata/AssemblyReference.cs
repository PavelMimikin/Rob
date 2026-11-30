using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct AssemblyReference
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly uint _treatmentAndRowId;

		private static readonly Version s_version_4_0_0_0;

		private int RowId
		{
			get
			{
				return 0;
			}
		}

		private bool IsVirtual
		{
			get
			{
				return false;
			}
		}

		public Version Version
		{
			get
			{
				return null;
			}
		}

		public AssemblyFlags Flags
		{
			get
			{
				return (AssemblyFlags)0;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public StringHandle Culture
		{
			get
			{
				return default(StringHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle PublicKeyOrToken
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle HashValue
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		public AssemblyName GetAssemblyName()
		{
			return null;
		}

		internal AssemblyReference(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		private Version GetVirtualVersion()
		{
			return null;
		}

		private AssemblyFlags GetVirtualFlags()
		{
			return (AssemblyFlags)0;
		}

		private StringHandle GetVirtualName()
		{
			return default(StringHandle);
		}

		private StringHandle.VirtualIndex GetVirtualNameIndex(AssemblyReferenceHandle.VirtualIndex index)
		{
			return StringHandle.VirtualIndex.System_Runtime_WindowsRuntime;
		}

		private StringHandle GetVirtualCulture()
		{
			return default(StringHandle);
		}

		private System.Reflection.Metadata.BlobHandle GetVirtualPublicKeyOrToken()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		private System.Reflection.Metadata.BlobHandle GetVirtualHashValue()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		private CustomAttributeHandleCollection GetVirtualCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
