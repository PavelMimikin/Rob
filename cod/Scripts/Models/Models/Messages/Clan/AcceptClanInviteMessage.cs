using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan
{
	public class AcceptClanInviteMessage : Message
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

		public AcceptClanInviteMessage(string clanId)
		{
		}

		public AcceptClanInviteMessage()
		{
		}
	}
}
