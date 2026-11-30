using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Chat
{
	public abstract class SendMessageInChatMessage : Message
	{
		private readonly IPrimitiveData<string> _message;

		public string Message
		{
			get
			{
				return null;
			}
		}

		protected SendMessageInChatMessage(string message)
		{
		}

		protected SendMessageInChatMessage()
		{
		}
	}
}
