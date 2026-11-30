using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan
{
	public class InviteClanMessage : Message
	{
		private readonly IPrimitiveData<long> _publicId;

		public long PublicId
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

		public InviteClanMessage(long publicId)
		{
		}

		public InviteClanMessage()
		{
		}
	}
}
