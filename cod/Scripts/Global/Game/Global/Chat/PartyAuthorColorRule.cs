using Game.Global.Party;
using Game.Global.UserColor;

namespace Game.Global.Chat
{
	public class PartyAuthorColorRule : IChatAuthorColorRule
	{
		private readonly PartyModel _partyModel;

		public PartyAuthorColorRule(PartyModel partyModel)
		{
		}

		public bool TryGetColorType(long publicId, out UserColorType colorType)
		{
			colorType = default(UserColorType);
			return false;
		}
	}
}
