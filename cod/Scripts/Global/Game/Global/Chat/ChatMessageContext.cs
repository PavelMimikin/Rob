using System.Runtime.CompilerServices;
using ColorTheme;

namespace Game.Global.Chat
{
	public struct ChatMessageContext
	{
		public enum ParseSafety
		{
			NoParse = 0,
			Parse = 1
		}

		public string Color
		{
			[IsReadOnly]
			get;
			set; }

		public PaletteColor BackgroundColor
		{
			[IsReadOnly]
			get;
			set; }

		public string Message
		{
			[IsReadOnly]
			get;
			set; }

		public string Author
		{
			[IsReadOnly]
			get;
			set; }

		public string Time
		{
			[IsReadOnly]
			get;
			set; }

		public ParseSafety Safety
		{
			[IsReadOnly]
			get;
			set; }
	}
}
