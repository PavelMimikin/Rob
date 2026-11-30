using System.Runtime.CompilerServices;
using System.Text.Unicode;

namespace System.Text.Encodings.Web
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class JavaScriptEncoder : TextEncoder
	{
		public static JavaScriptEncoder Default
		{
			get
			{
				return null;
			}
		}

		public static JavaScriptEncoder UnsafeRelaxedJsonEscaping
		{
			get
			{
				return null;
			}
		}

		public static JavaScriptEncoder Create(TextEncoderSettings settings)
		{
			return null;
		}

		public static JavaScriptEncoder Create(params UnicodeRange[] allowedRanges)
		{
			return null;
		}
	}
}
