using System.Text.Unicode;

namespace System.Text.Encodings.Web;

internal abstract class JavaScriptEncoder : TextEncoder
{
	public static JavaScriptEncoder Default => null;

	public static JavaScriptEncoder UnsafeRelaxedJsonEscaping => null;

	public static JavaScriptEncoder Create(TextEncoderSettings settings)
	{
		return null;
	}

	public static JavaScriptEncoder Create(params UnicodeRange[] allowedRanges)
	{
		return null;
	}
}
