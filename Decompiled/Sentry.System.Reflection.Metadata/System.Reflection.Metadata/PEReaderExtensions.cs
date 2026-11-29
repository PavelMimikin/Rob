using System.ComponentModel;
using System.Reflection.PortableExecutable;

namespace System.Reflection.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
internal static class PEReaderExtensions
{
	public static MethodBodyBlock GetMethodBody(this PEReader peReader, int relativeVirtualAddress)
	{
		return null;
	}

	public static MetadataReader GetMetadataReader(this PEReader peReader)
	{
		return null;
	}

	public static MetadataReader GetMetadataReader(this PEReader peReader, MetadataReaderOptions options)
	{
		return null;
	}

	public static MetadataReader GetMetadataReader(this PEReader peReader, MetadataReaderOptions options, MetadataStringDecoder? utf8Decoder)
	{
		return null;
	}
}
