using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	internal sealed class CorHeader
	{
		[CompilerGenerated]
		private readonly ushort _003CMajorRuntimeVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMinorRuntimeVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CMetadataDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.CorFlags _003CFlags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEntryPointTokenOrRelativeVirtualAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CResourcesDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CStrongNameSignatureDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CCodeManagerTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CVtableFixupsDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CExportAddressTableJumpsDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CManagedNativeHeaderDirectory_003Ek__BackingField;

		public ushort MajorRuntimeVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMajorRuntimeVersion_003Ek__BackingField;
			}
		}

		public ushort MinorRuntimeVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMinorRuntimeVersion_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry MetadataDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CMetadataDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.CorFlags Flags
		{
			[CompilerGenerated]
			get
			{
				return _003CFlags_003Ek__BackingField;
			}
		}

		public int EntryPointTokenOrRelativeVirtualAddress
		{
			[CompilerGenerated]
			get
			{
				return _003CEntryPointTokenOrRelativeVirtualAddress_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ResourcesDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CResourcesDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry StrongNameSignatureDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CStrongNameSignatureDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry CodeManagerTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CCodeManagerTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry VtableFixupsDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CVtableFixupsDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ExportAddressTableJumpsDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CExportAddressTableJumpsDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ManagedNativeHeaderDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CManagedNativeHeaderDirectory_003Ek__BackingField;
			}
		}

		internal CorHeader(ref System.Reflection.PortableExecutable.PEBinaryReader reader)
		{
		}
	}
}
