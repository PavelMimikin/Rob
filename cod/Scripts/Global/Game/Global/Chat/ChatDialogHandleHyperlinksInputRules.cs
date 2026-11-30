using Models.Models.PublicId;

namespace Game.Global.Chat
{
	public class ChatDialogHandleHyperlinksInputRules
	{
		private readonly PublicIdModel _publicIdModel;

		public ChatDialogHandleHyperlinksInputRules(PublicIdModel publicIdModel)
		{
		}

		public bool TryBuildContext(string link, ChatMessageModel message, out ChatContext context)
		{
			context = default(ChatContext);
			return false;
		}

		private bool TryParseAttachmentType(string link, out ChatAttachmentModel.Type type, out long publicId)
		{
			type = default(ChatAttachmentModel.Type);
			publicId = default(long);
			return false;
		}

		private ChatContext BuildContext(ChatMessageModel msg, ChatAttachmentModel.Type type, long publicId)
		{
			return default(ChatContext);
		}

		private bool TryBuildContextFromAttachment(ChatAttachmentModel.Type type, long publicId, ChatAttachmentModel attachment, out ChatContext context)
		{
			context = default(ChatContext);
			return false;
		}
	}
}
