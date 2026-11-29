using System.Text;

namespace System.Reflection.Metadata;

internal class MetadataStringDecoder
{
	public Encoding Encoding { get; }

	public static MetadataStringDecoder DefaultUTF8 { get; }

	public MetadataStringDecoder(Encoding encoding)
	{
	}

	public unsafe virtual string GetString(byte* bytes, int byteCount)
	{
		return null;
	}
}
