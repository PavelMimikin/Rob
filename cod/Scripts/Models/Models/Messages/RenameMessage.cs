using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages
{
	public class RenameMessage : Message
	{
		private readonly NicknameData _nickname;

		public string Nickname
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

		public RenameMessage(string nickname)
		{
		}

		public RenameMessage()
		{
		}
	}
}
