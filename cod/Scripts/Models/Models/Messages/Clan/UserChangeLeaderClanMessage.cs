using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan
{
	public class UserChangeLeaderClanMessage : Message
	{
		private readonly IPrimitiveData<long> _memberPublicId;

		public long MemberPublicId
		{
			get
			{
				return 0L;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public UserChangeLeaderClanMessage(long publicId)
		{
		}

		public UserChangeLeaderClanMessage()
		{
		}
	}
}
