using Game.Global.UserColor;

namespace Game.Global.Chat
{
	public class ConstantAuthorColorRule : IChatAuthorColorRule
	{
		private readonly UserColorType _colorType;

		public ConstantAuthorColorRule(UserColorType colorType)
		{
		}

		public bool TryGetColorType(long publicId, out UserColorType colorType)
		{
			colorType = default(UserColorType);
			return false;
		}
	}
}
