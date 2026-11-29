using System.Text.Unicode;

namespace System.Text.Encodings.Web;

internal abstract class HtmlEncoder : TextEncoder
{
	public static HtmlEncoder Default => null;

	public static HtmlEncoder Create(TextEncoderSettings settings)
	{
		return null;
	}

	public static HtmlEncoder Create(params UnicodeRange[] allowedRanges)
	{
		return null;
	}
}
