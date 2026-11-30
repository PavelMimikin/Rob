using Game.Global.UserColor;
using Models.Models.PublicId;

namespace Game.Global.Chat
{
	public class PlayerAuthorColorRule : IChatAuthorColorRule
	{
		private readonly PublicIdModel _publicIdModel;

		public PlayerAuthorColorRule(PublicIdModel publicIdModel)
		{
		}

		public bool TryGetColorType(long publicId, out UserColorType colorType)
		{
			colorType = default(UserColorType);
			return false;
		}
	}
}
