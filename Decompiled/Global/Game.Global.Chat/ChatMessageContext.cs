using ColorTheme;

namespace Game.Global.Chat;

public struct ChatMessageContext
{
	public enum ParseSafety
	{
		NoParse,
		Parse
	}

	public string Color { get; set; }

	public PaletteColor BackgroundColor { get; set; }

	public string Message { get; set; }

	public string Author { get; set; }

	public string Time { get; set; }

	public ParseSafety Safety { get; set; }
}
