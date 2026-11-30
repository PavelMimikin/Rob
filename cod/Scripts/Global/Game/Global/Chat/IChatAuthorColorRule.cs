using Game.Global.UserColor;

namespace Game.Global.Chat
{
	public interface IChatAuthorColorRule
	{
		bool TryGetColorType(long publicId, out UserColorType colorType);
	}
}
