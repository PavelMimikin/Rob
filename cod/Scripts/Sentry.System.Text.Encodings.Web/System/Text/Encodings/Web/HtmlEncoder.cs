using System.Runtime.CompilerServices;
using System.Text.Unicode;

namespace System.Text.Encodings.Web
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class HtmlEncoder : TextEncoder
	{
		public static HtmlEncoder Default
		{
			get
			{
				return null;
			}
		}

		public static HtmlEncoder Create(TextEncoderSettings settings)
		{
			return null;
		}

		public static HtmlEncoder Create(params UnicodeRange[] allowedRanges)
		{
			return null;
		}
	}
}
