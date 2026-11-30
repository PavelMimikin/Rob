using System.Collections.Immutable;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PEHeaders
	{
		private readonly System.Reflection.PortableExecutable.CoffHeader _coffHeader;

		private readonly System.Reflection.PortableExecutable.PEHeader _peHeader;

		private readonly System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.SectionHeader> _sectionHeaders;

		private readonly System.Reflection.PortableExecutable.CorHeader _corHeader;

		private readonly bool _isLoadedImage;

		private readonly int _metadataStartOffset;

		private readonly int _metadataSize;

		private readonly int _coffHeaderStartOffset;

		private readonly int _corHeaderStartOffset;

		private readonly int _peHeaderStartOffset;

		internal const ushort DosSignature = 23117;

		internal const int PESignatureOffsetLocation = 60;

		internal const uint PESignature = 17744u;

		internal const int PESignatureSize = 4;

		public int MetadataStartOffset
		{
			get
			{
				return 0;
			}
		}

		public int MetadataSize
		{
			get
			{
				return 0;
			}
		}

		public System.Reflection.PortableExecutable.CoffHeader CoffHeader
		{
			get
			{
				return null;
			}
		}

		public int CoffHeaderStartOffset
		{
			get
			{
				return 0;
			}
		}

		public bool IsCoffOnly
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		public System.Reflection.PortableExecutable.PEHeader PEHeader
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public int PEHeaderStartOffset
		{
			get
			{
				return 0;
			}
		}

		[Nullable(0)]
		public System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.SectionHeader> SectionHeaders
		{
			[NullableContext(0)]
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.SectionHeader>);
			}
		}

		[Nullable(2)]
		public System.Reflection.PortableExecutable.CorHeader CorHeader
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public int CorHeaderStartOffset
		{
			get
			{
				return 0;
			}
		}

		public bool IsConsoleApplication
		{
			get
			{
				return false;
			}
		}

		public bool IsDll
		{
			get
			{
				return false;
			}
		}

		public bool IsExe
		{
			get
			{
				return false;
			}
		}

		public PEHeaders(Stream peStream)
		{
		}

		public PEHeaders(Stream peStream, int size)
		{
		}

		public PEHeaders(Stream peStream, int size, bool isLoadedImage)
		{
		}

		private bool TryCalculateCorHeaderOffset(long peStreamSize, out int startOffset)
		{
			startOffset = default(int);
			return false;
		}

		private void SkipDosHeader(ref System.Reflection.PortableExecutable.PEBinaryReader reader, out bool isCOFFOnly)
		{
			isCOFFOnly = default(bool);
		}

		private System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.SectionHeader> ReadSectionHeaders(ref System.Reflection.PortableExecutable.PEBinaryReader reader)
		{
			return default(System.Collections.Immutable.ImmutableArray<System.Reflection.PortableExecutable.SectionHeader>);
		}

		public bool TryGetDirectoryOffset(System.Reflection.PortableExecutable.DirectoryEntry directory, out int offset)
		{
			offset = default(int);
			return false;
		}

		internal bool TryGetDirectoryOffset(System.Reflection.PortableExecutable.DirectoryEntry directory, out int offset, bool canCrossSectionBoundary)
		{
			offset = default(int);
			return false;
		}

		public int GetContainingSectionIndex(int relativeVirtualAddress)
		{
			return 0;
		}

		internal int IndexOfSection(string name)
		{
			return 0;
		}

		private void CalculateMetadataLocation(long peImageSize, out int start, out int size)
		{
			start = default(int);
			size = default(int);
		}
	}
}
