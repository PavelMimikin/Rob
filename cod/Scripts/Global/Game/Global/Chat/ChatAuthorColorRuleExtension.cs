using Game.Global.UserColor;

namespace Game.Global.Chat
{
	public static class ChatAuthorColorRuleExtension
	{
		public static UserColorType GetColorType(this IChatAuthorColorRule[] authorColorRules, long publicId)
		{
			return UserColorType.Player;
		}
	}
}
