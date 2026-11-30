using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Models
{
	public class SetNicknameMessage : Message
	{
		private readonly IPrimitiveData<string> _nickname;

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

		public SetNicknameMessage(string nickname)
		{
		}

		public SetNicknameMessage()
		{
		}
	}
}
