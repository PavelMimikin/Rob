using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Models.SocialModels;

namespace Models.Messages.Chat
{
	public class SetChatFilterSettingsMessage : Message
	{
		private readonly IPrimitiveData<PrivateChatFilterDescription> _privateChatFilter;

		public PrivateChatFilterDescription PrivateChatFilter
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SetChatFilterSettingsMessage(PrivateChatFilterDescription privateChatFilterType)
		{
		}

		public SetChatFilterSettingsMessage()
		{
		}
	}
}
