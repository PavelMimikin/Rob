using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct AssemblyDefinition
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		public AssemblyHashAlgorithm HashAlgorithm
		{
			get
			{
				return AssemblyHashAlgorithm.None;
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

		public System.Reflection.Metadata.BlobHandle PublicKey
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

		internal AssemblyDefinition(System.Reflection.Metadata.MetadataReader reader)
		{
			_reader = null;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes()
		{
			return default(DeclarativeSecurityAttributeHandleCollection);
		}
	}
}
