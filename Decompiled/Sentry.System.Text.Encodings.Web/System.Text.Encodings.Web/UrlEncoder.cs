using System.Text.Unicode;

namespace System.Text.Encodings.Web;

internal abstract class UrlEncoder : TextEncoder
{
	public static UrlEncoder Default => null;

	public static UrlEncoder Create(TextEncoderSettings settings)
	{
		return null;
	}

	public static UrlEncoder Create(params UnicodeRange[] allowedRanges)
	{
		return null;
	}
}
