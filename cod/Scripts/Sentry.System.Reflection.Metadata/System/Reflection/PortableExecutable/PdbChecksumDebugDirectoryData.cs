using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[IsReadOnly]
	internal struct PdbChecksumDebugDirectoryData
	{
		[CompilerGenerated]
		private readonly string _003CAlgorithmName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<byte> _003CChecksum_003Ek__BackingField;

		[Nullable(1)]
		public string AlgorithmName
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CAlgorithmName_003Ek__BackingField;
			}
		}

		public System.Collections.Immutable.ImmutableArray<byte> Checksum
		{
			[CompilerGenerated]
			get
			{
				return _003CChecksum_003Ek__BackingField;
			}
		}

		internal PdbChecksumDebugDirectoryData([Nullable(1)] string algorithmName, System.Collections.Immutable.ImmutableArray<byte> checksum)
		{
			_003CAlgorithmName_003Ek__BackingField = null;
			_003CChecksum_003Ek__BackingField = default(System.Collections.Immutable.ImmutableArray<byte>);
		}
	}
}
