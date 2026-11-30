using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class GetClanInfoMessage : Message
	{
		private readonly IPrimitiveData<string> _clanId;

		public string ClanId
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

		public GetClanInfoMessage(string clanId)
		{
		}

		public GetClanInfoMessage()
		{
		}
	}
}
