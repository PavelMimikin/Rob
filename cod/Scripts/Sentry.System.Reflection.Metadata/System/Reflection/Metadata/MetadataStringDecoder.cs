using System.Runtime.CompilerServices;
using System.Text;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class MetadataStringDecoder
	{
		[CompilerGenerated]
		private readonly Encoding _003CEncoding_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MetadataStringDecoder _003CDefaultUTF8_003Ek__BackingField;

		public Encoding Encoding
		{
			[CompilerGenerated]
			get
			{
				return _003CEncoding_003Ek__BackingField;
			}
		}

		public static MetadataStringDecoder DefaultUTF8
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultUTF8_003Ek__BackingField;
			}
		}

		public MetadataStringDecoder(Encoding encoding)
		{
		}

		[NullableContext(0)]
		public unsafe virtual string GetString(byte* bytes, int byteCount)
		{
			return null;
		}
	}
}
