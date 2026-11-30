using System.Runtime.CompilerServices;
using System.Text.Unicode;

namespace System.Text.Encodings.Web
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class UrlEncoder : TextEncoder
	{
		public static UrlEncoder Default
		{
			get
			{
				return null;
			}
		}

		public static UrlEncoder Create(TextEncoderSettings settings)
		{
			return null;
		}

		public static UrlEncoder Create(params UnicodeRange[] allowedRanges)
		{
			return null;
		}
	}
}
