using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Models.Models.PublicId;

namespace Game.Global.Chat
{
	public class ChatSpamRules
	{
		private readonly PublicIdModel _publicIdModel;

		private readonly List<string> _spamWords;

		private readonly List<Regex> _linkRegexes;

		private readonly StringBuilder _lettersBuilder;

		public ChatSpamRules(PublicIdModel publicIdModel)
		{
		}

		public void SetChatViewDescription(ChatViewDescription chatViewDescription)
		{
		}

		public static bool IsPlayerMessage(ChatMessageModel message)
		{
			return false;
		}

		public bool IsMyMessage(ChatMessageModel message)
		{
			return false;
		}

		public static string GetComparableText(string message)
		{
			return null;
		}

		public static bool IsSameText(string comparableText, string message)
		{
			return false;
		}

		public bool IsForbidden(string message)
		{
			return false;
		}

		private bool ContainsLink(string message)
		{
			return false;
		}

		private bool ContainsSpamWord(string message)
		{
			return false;
		}

		private string KeepLettersAndDigits(string text)
		{
			return null;
		}
	}
}
