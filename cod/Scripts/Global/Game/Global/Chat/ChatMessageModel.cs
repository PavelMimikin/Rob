using Game.Global.UserColor;
using UnityEngine.Pool;

namespace Game.Global.Chat
{
	public class ChatMessageModel
	{
		public string Message;

		public string AuthorClanTag;

		public string AuthorNickname;

		public UserColorType AuthorNicknameColorType;

		public long PublicId;

		public long ClientDrawTs;

		public long ServerReceiveTs;

		public ChatMessageType Type;

		public bool IsPrivate;

		public ChatMessageComposition Composition;

		public ChatAttachmentModel Attachment0;

		public ChatAttachmentModel Attachment1;

		public static readonly ObjectPool<ChatMessageModel> Pool;

		private int _refCount;

		public bool HasFlag(ChatMessageComposition composition)
		{
			return false;
		}

		private void Clear()
		{
		}

		public void IncReference()
		{
		}

		public void DecReference()
		{
		}
	}
}
