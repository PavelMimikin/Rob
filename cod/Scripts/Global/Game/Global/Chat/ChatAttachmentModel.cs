using UnityEngine.Pool;

namespace Game.Global.Chat
{
	public class ChatAttachmentModel
	{
		public enum Type
		{
			User = 0
		}

		public Type AttachmentType;

		public long UserPublicId;

		public string UserClanTag;

		public string UserNickname;

		public static readonly ObjectPool<ChatAttachmentModel> Pool;

		private void Clear()
		{
		}
	}
}
