using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class UserFindClanMessage : Message
	{
		private readonly IPrimitiveData<string> _name;

		public string Name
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

		public UserFindClanMessage(string name)
		{
		}

		public UserFindClanMessage()
		{
		}
	}
}
